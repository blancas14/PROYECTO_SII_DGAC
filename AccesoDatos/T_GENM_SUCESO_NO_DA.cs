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
    public class T_GENM_SUCESO_NO_DA : BaseConexion
    {
        public T_GENM_SUCESO_NO prd_get_datos_operaciones(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_datos_operaciones", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Suceso_NO", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Suceso_NO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Empresa);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo);                    
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar_Aerod", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Naturaleza_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Precipita", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Intensidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Helada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Pista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Visibilidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Niebla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Turbulencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Titulo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Nube", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Data_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Ambiental", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Servicio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                    o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO = new T_GENM_NOTIFICADOR_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();
                    o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = new List<T_GEND_ARCHIVO_SSP>();
                    
                    o_Suceso_NO.FLG_SUCESO_NO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Empresa);
                    }
                    o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;

                    List<T_GENM_HABILITACION> l_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Habilitacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_HABILITACION.Add(o_Habilitacion);
                    }
                    o_Suceso_NO.l_T_GENM_HABILITACION = l_GENM_HABILITACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.l_T_MAE_AERODROMO = l_MAE_AERODROMO;

                    //Datos del Notificador
                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;
                    
                    //Datos de la Aeronave
                    /*List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA = Aeronave;*/

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_MAE_AERODROMO = l_Aerodromo;

                    List<T_MAE_NATURALEZA_VUELO> l_Naturaleza_Vuelo = new List<T_MAE_NATURALEZA_VUELO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_NATURALEZA_VUELO o_Naturaleza_Vuelo = new T_MAE_NATURALEZA_VUELO();
                        o_Naturaleza_Vuelo.ID_NATURALEZA_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_NATURALEZA_VUELO"]);
                        o_Naturaleza_Vuelo.XID_NATURALEZA_VUELO = CShrapEncryption.EncryptString(dr["ID_NATURALEZA_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Naturaleza_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Naturaleza_Vuelo.Add(o_Naturaleza_Vuelo);
                    }
                    o_Suceso_NO.l_T_MAE_NATURALEZA_VUELO = l_Naturaleza_Vuelo;

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;

                    //Datos Ambientales
                    
                    List<T_MAE_TIPO_PRECIPITACION> l_Tipo_Precipitacion = new List<T_MAE_TIPO_PRECIPITACION>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TIPO_PRECIPITACION o_Tipo_Precipitacion = new T_MAE_TIPO_PRECIPITACION();
                        o_Tipo_Precipitacion.ID_TIPO_PRECIPITACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRECIPITACION"]);
                        o_Tipo_Precipitacion.XID_TIPO_PRECIPITACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PRECIPITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Precipitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Precipitacion.Add(o_Tipo_Precipitacion);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION = l_Tipo_Precipitacion;

                    List<T_MAE_TIPO_INTENSIDAD> l_Tipo_Intensidad = new List<T_MAE_TIPO_INTENSIDAD>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_TIPO_INTENSIDAD o_Tipo_Intensidad = new T_MAE_TIPO_INTENSIDAD();
                        o_Tipo_Intensidad.ID_TIPO_INTENSIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INTENSIDAD"]);
                        o_Tipo_Intensidad.XID_TIPO_INTENSIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_INTENSIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Intensidad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Intensidad.Add(o_Tipo_Intensidad);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD = l_Tipo_Intensidad;

                    List<T_MAE_TIPO_HELADA> l_Tipo_Helada = new List<T_MAE_TIPO_HELADA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_HELADA o_Tipo_Helada = new T_MAE_TIPO_HELADA();
                        o_Tipo_Helada.ID_TIPO_HELADA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_HELADA"]);
                        o_Tipo_Helada.XID_TIPO_HELADA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELADA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Helada.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Helada.Add(o_Tipo_Helada);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_HELADA = l_Tipo_Helada;

                    List<T_MAE_ESTADO_PISTA> l_Estado_Pista = new List<T_MAE_ESTADO_PISTA>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_ESTADO_PISTA o_Estado_Pista = new T_MAE_ESTADO_PISTA();
                        o_Estado_Pista.ID_ESTADO_PISTA = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PISTA"]);
                        o_Estado_Pista.XID_ESTADO_PISTA = CShrapEncryption.EncryptString(dr["ID_ESTADO_PISTA"].ToString(), VariablesWeb.AuthKey);
                        o_Estado_Pista.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Estado_Pista.Add(o_Estado_Pista);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_ESTADO_PISTA = l_Estado_Pista;

                    List<T_MAE_TIPO_CATEGORIA> l_Tipo_Categoria = new List<T_MAE_TIPO_CATEGORIA>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_TIPO_CATEGORIA o_Tipo_Categoria = new T_MAE_TIPO_CATEGORIA();
                        o_Tipo_Categoria.ID_TIPO_CATEGORIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CATEGORIA"]);
                        o_Tipo_Categoria.XID_TIPO_CATEGORIA = CShrapEncryption.EncryptString(dr["ID_TIPO_CATEGORIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Categoria.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Categoria.Add(o_Tipo_Categoria);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA = l_Tipo_Categoria;

                    List<T_MAE_TIPO_VISIBILIDAD> l_Tipo_Visibilidad = new List<T_MAE_TIPO_VISIBILIDAD>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_TIPO_VISIBILIDAD o_Tipo_Visibilidad = new T_MAE_TIPO_VISIBILIDAD();
                        o_Tipo_Visibilidad.ID_TIPO_VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_VISIBILIDAD"]);
                        o_Tipo_Visibilidad.XID_TIPO_VISIBILIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_VISIBILIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Visibilidad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Visibilidad.Add(o_Tipo_Visibilidad);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD = l_Tipo_Visibilidad;

                    List<T_MAE_TIPO_NIEBLA> l_Tipo_Niebla = new List<T_MAE_TIPO_NIEBLA>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_MAE_TIPO_NIEBLA o_Tipo_Niebla = new T_MAE_TIPO_NIEBLA();
                        o_Tipo_Niebla.ID_TIPO_NIEBLA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NIEBLA"]);
                        o_Tipo_Niebla.XID_TIPO_NIEBLA = CShrapEncryption.EncryptString(dr["ID_TIPO_NIEBLA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Niebla.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Niebla.Add(o_Tipo_Niebla);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA = l_Tipo_Niebla;
                                        
                    List<T_MAE_TIPO_TURBULENCIA> l_Tipo_Turbulencia = new List<T_MAE_TIPO_TURBULENCIA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_MAE_TIPO_TURBULENCIA o_Tipo_Turbulencia = new T_MAE_TIPO_TURBULENCIA();
                        o_Tipo_Turbulencia.ID_TIPO_TURBULENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_TURBULENCIA"]);
                        o_Tipo_Turbulencia.XID_TIPO_TURBULENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_TURBULENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Turbulencia.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Turbulencia.Add(o_Tipo_Turbulencia);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA = l_Tipo_Turbulencia;

                    List<T_MAE_TITULO_SUCESO_NO> l_Titulo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Titulo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Titulo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Titulo_Suceso.XID_TITULO_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_TITULO_SUCESO_NO"].ToString(), VariablesWeb.AuthKey);
                        o_Titulo_Suceso.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Titulo_Suceso.Add(o_Titulo_Suceso);
                    }
                    o_Suceso_NO.l_T_MAE_TITULO_SUCESO_NO = l_Titulo_Suceso;

                    List<T_MAE_TIPO_NUBE> l_Tipo_Nube = new List<T_MAE_TIPO_NUBE>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_MAE_TIPO_NUBE o_Tipo_Nube = new T_MAE_TIPO_NUBE();
                        o_Tipo_Nube.ID_TIPO_NUBE = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NUBE"]);
                        o_Tipo_Nube.XID_TIPO_NUBE = CShrapEncryption.EncryptString(dr["ID_TIPO_NUBE"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Nube.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Nube.Add(o_Tipo_Nube);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.l_T_MAE_TIPO_NUBE = l_Tipo_Nube;

                    //List<T_MAE_UNIDAD_MEDIDA_NO> l_Unidad_Medida = new List<T_MAE_UNIDAD_MEDIDA_NO>();
                    //foreach (DataRow dr in ds.Tables[16].Rows)
                    //{
                    //    T_MAE_UNIDAD_MEDIDA_NO o_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA_NO();
                    //    o_Unidad_Medida.ID_UNIDAD_MEDIDA_NO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_MEDIDA_NO"]);
                    //    o_Unidad_Medida.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                    //    l_Unidad_Medida.Add(o_Unidad_Medida);
                    //}
                    //o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_MAE_UNIDAD_MEDIDA_NO = l_Unidad_Medida;

                    o_Suceso_NO.RAZON_SOCIAL = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
                    o_Suceso_NO.XID_PERSONA_JURIDICA = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].XPERSONAJURIDICA;

                    List<T_MAE_TIPO_SERVICIO_SSP> l_Tipo_Servicio = new List<T_MAE_TIPO_SERVICIO_SSP>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_SERVICIO_SSP o_Tipo_Servicio = new T_MAE_TIPO_SERVICIO_SSP();
                        o_Tipo_Servicio.ID_TIPO_SERVICIO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_SSP"]);
                        o_Tipo_Servicio.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Servicio.Add(o_Tipo_Servicio);
                    }
                    o_Suceso_NO.l_T_MAE_TIPO_SERVICIO_SSP = l_Tipo_Servicio;

                    if(o_Suceso_NO.FLG_SUCESO_NO)
                    {
                        foreach (DataRow dr in ds.Tables[17].Rows)
                        {
                            o_Suceso_NO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                            o_Suceso_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                            o_Suceso_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                            o_Suceso_NO.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                            o_Suceso_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                            o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dr["LOCALIZACION"]);
                            o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                            o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                            o_Suceso_NO.XID_NATURALEZA_VUELO = CShrapEncryption.EncryptString(dr["ID_NATURALEZA_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TIPO_SERVICIO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_SSP"]);
                            o_Suceso_NO.HOUR = DataUtil.ObjectToIntTryParse(o_Suceso_NO.HORA_SUCESO.Split(':')[0].ToString());
                            o_Suceso_NO.MINUTES = DataUtil.ObjectToStringTryParse(o_Suceso_NO.HORA_SUCESO.Split(':')[1].ToString());
                            o_Suceso_NO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_NOTIFICADOR"]);
                            o_Suceso_NO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FEC_REG"]);
                            o_Suceso_NO.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["OBS_TITULO"]);
                            o_Suceso_NO.FLG_VALIDA_ENVIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ENVIADO"].ToString().Trim()));

                        }

                        foreach (DataRow dr in ds.Tables[18].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        }

                        foreach (DataRow dr in ds.Tables[19].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_DATOS_AMBIENTALES_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_AMBIENTALES_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(dr["DIRECCION_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB = DataUtil.ObjectToDecimalTryParse(dr["VELOCIDAD_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE = CShrapEncryption.EncryptString(dr["ID_TIPO_NUBE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB = DataUtil.ObjectToDecimalTryParse(dr["ALTITUD_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB = DataUtil.ObjectToStringTryParse(dr["UN_OCTAVO_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["VISIBILIDAD"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA = DataUtil.ObjectToDecimalTryParse(dr["TEMPERATURA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PRECIPITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_INTENSIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA = CShrapEncryption.EncryptString(dr["ID_ESTADO_PISTA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA = CShrapEncryption.EncryptString(dr["ID_TIPO_CATEGORIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_HELADA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELADA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_TURBULENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_VISIBILIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA = CShrapEncryption.EncryptString(dr["ID_TIPO_NIEBLA"].ToString().Trim(), VariablesWeb.AuthKey);
                        }

                        List<T_GEND_ARCHIVO_SSP> l_Archivo = new List<T_GEND_ARCHIVO_SSP>();
                        foreach (DataRow dr in ds.Tables[21].Rows)
                        {
                            T_GEND_ARCHIVO_SSP o_Archivo = new T_GEND_ARCHIVO_SSP();
                            o_Archivo.XID_ARCHIVO_SSP = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SSP"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_SSP"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = l_Archivo;

                    }

                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public T_GENM_SUCESO_NO prd_get_datos_aga(T_GENM_SUCESO_NO Suceso_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_datos_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Suceso_NO", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Suceso_NO.ID_SUCESO_NO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Suceso_NO.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Suceso_NO.ID_TIPO_SUCESO_NO);
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar_Aerod", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Titulo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Ubicacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Data_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_VEHICULO_NO = new T_GENM_DATOS_VEHICULO_NO();
                    o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO = new T_GENM_NOTIFICADOR_NO();
                    o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = new List<T_GEND_ARCHIVO_SSP>();
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();

                    o_Suceso_NO.FLG_SUCESO_NO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Empresa);
                    }
                    o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;
                    
                    List<T_GENM_HABILITACION> l_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Habilitacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_HABILITACION.Add(o_Habilitacion);
                    }
                    o_Suceso_NO.l_T_GENM_HABILITACION = l_GENM_HABILITACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.l_T_MAE_AERODROMO = l_MAE_AERODROMO;

                    List<T_MAE_TITULO_SUCESO_NO> l_Titulo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Titulo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Titulo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Titulo_Suceso.XID_TITULO_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_TITULO_SUCESO_NO"].ToString(), VariablesWeb.AuthKey);
                        o_Titulo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Titulo_Suceso.FLG_VISTA = DataUtil.ObjectToIntTryParse(dr["FLG_VISTA"]);
                        o_Titulo_Suceso.ID_TITULO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_ORIGEN"]);
                        o_Titulo_Suceso.XID_DET_TITULO_SUCESO_NO = DataUtil.ObjectToStringTryParse(dr["ID_DET_TITULO_SUCESO_NO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_DET_TITULO_SUCESO_NO"].ToString(), VariablesWeb.AuthKey);
                        l_Titulo_Suceso.Add(o_Titulo_Suceso);
                    }
                    o_Suceso_NO.l_T_MAE_TITULO_SUCESO_NO = l_Titulo_Suceso;

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;  

                    //Datos AGA  
                   
                    o_Suceso_NO.RAZON_SOCIAL = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
                    o_Suceso_NO.XID_PERSONA_JURIDICA = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].XPERSONAJURIDICA;
                    //o_Suceso_NO.XID_GIRO = o_Suceso_NO.l_T_GENM_GIRO[0].XGIRO;
                    //o_Suceso_NO.DESC_GIRO = o_Suceso_NO.l_T_GENM_GIRO[0].DESCRIPCION;

                    List<T_MAE_UBICACION_SUCESO> l_Ubicacion_Suceso = new List<T_MAE_UBICACION_SUCESO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_UBICACION_SUCESO o_Ubicacion_Suceso = new T_MAE_UBICACION_SUCESO();
                        o_Ubicacion_Suceso.ID_UBICACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_UBICACION_SUCESO"]);
                        o_Ubicacion_Suceso.XID_UBICACION_SUCESO = CShrapEncryption.EncryptString(dr["ID_UBICACION_SUCESO"].ToString(), VariablesWeb.AuthKey);
                        o_Ubicacion_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ubicacion_Suceso.Add(o_Ubicacion_Suceso);
                    }
                    o_Suceso_NO.l_T_MAE_UBICACION_SUCESO = l_Ubicacion_Suceso;
                    

                    if (o_Suceso_NO.FLG_SUCESO_NO)
                    {
                        foreach (DataRow dr in ds.Tables[6].Rows)
                        {
                            o_Suceso_NO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                            o_Suceso_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                            o_Suceso_NO.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                            o_Suceso_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);                            
                            o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dr["LOCALIZACION"]);
                            o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                            o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                            o_Suceso_NO.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.FLG_NOTIFICA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NOTIFICA"]));
                            o_Suceso_NO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                            o_Suceso_NO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_NOTIFICADOR"]);
                            o_Suceso_NO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FEC_REG"]);
                            o_Suceso_NO.FLG_VALIDA_ENVIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ENVIADO"].ToString().Trim()));
                            o_Suceso_NO.XID_UBICACION_SUCESO = CShrapEncryption.EncryptString(dr["ID_UBICACION_SUCESO"].ToString().Trim(), VariablesWeb.AuthKey);
                            
                        }

                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.NOMBRE_EXPLOTADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EXPLOTADOR"]);
                        }


                        List<T_GEND_ARCHIVO_SSP> l_Archivo = new List<T_GEND_ARCHIVO_SSP>();
                        foreach (DataRow dr in ds.Tables[8].Rows)
                        {
                            T_GEND_ARCHIVO_SSP o_Archivo = new T_GEND_ARCHIVO_SSP();
                            o_Archivo.XID_ARCHIVO_SSP = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SSP"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_SSP"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = l_Archivo;
                    }
                    
                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public T_GENM_SUCESO_NO prd_get_datos_ibis(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_datos_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Suceso_NO", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Suceso_NO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Empresa);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo);
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Naturaleza_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Precipita", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Intensidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Visibilidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Niebla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Turbulencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Nube", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tamano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ave_Observada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ave_Golpeada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Consecuencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Parte_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aves_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Afectacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Basico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Ambiental", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Data_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Especie_Ave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();                    
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_AVES_NO = new T_GENM_DATOS_AVES_NO();
                    o_Suceso_NO.o_T_GENM_AFECTACION = new T_GENM_AFECTACION();
                    o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = new List<T_GEND_ARCHIVO_SSP>();
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.o_T_GENM_DATOS_MOTOR_NO = new T_GENM_DATOS_MOTOR_NO();
                    
                    o_Suceso_NO.FLG_SUCESO_NO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Empresa);
                    }
                    o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;

                    List<T_GENM_HABILITACION> l_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Habilitacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_HABILITACION.Add(o_Habilitacion);
                    }
                    o_Suceso_NO.l_T_GENM_HABILITACION = l_GENM_HABILITACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.l_T_MAE_AERODROMO = l_MAE_AERODROMO;

                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_MAE_AERODROMO = l_MAE_AERODROMO;

                    List<T_MAE_NATURALEZA_VUELO> l_Naturaleza_Vuelo = new List<T_MAE_NATURALEZA_VUELO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_NATURALEZA_VUELO o_Naturaleza_Vuelo = new T_MAE_NATURALEZA_VUELO();
                        o_Naturaleza_Vuelo.ID_NATURALEZA_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_NATURALEZA_VUELO"]);
                        o_Naturaleza_Vuelo.XID_NATURALEZA_VUELO = CShrapEncryption.EncryptString(dr["ID_NATURALEZA_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Naturaleza_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Naturaleza_Vuelo.Add(o_Naturaleza_Vuelo);
                    }
                    o_Suceso_NO.l_T_MAE_NATURALEZA_VUELO = l_Naturaleza_Vuelo;

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;

                    //Datos Ambientales

                    List<T_MAE_TIPO_PRECIPITACION> l_Tipo_Precipitacion = new List<T_MAE_TIPO_PRECIPITACION>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_PRECIPITACION o_Tipo_Precipitacion = new T_MAE_TIPO_PRECIPITACION();
                        o_Tipo_Precipitacion.ID_TIPO_PRECIPITACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRECIPITACION"]);
                        o_Tipo_Precipitacion.XID_TIPO_PRECIPITACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PRECIPITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Precipitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Precipitacion.Add(o_Tipo_Precipitacion);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION = l_Tipo_Precipitacion;

                    List<T_MAE_TIPO_INTENSIDAD> l_Tipo_Intensidad = new List<T_MAE_TIPO_INTENSIDAD>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_INTENSIDAD o_Tipo_Intensidad = new T_MAE_TIPO_INTENSIDAD();
                        o_Tipo_Intensidad.ID_TIPO_INTENSIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INTENSIDAD"]);
                        o_Tipo_Intensidad.XID_TIPO_INTENSIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_INTENSIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Intensidad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Intensidad.Add(o_Tipo_Intensidad);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD = l_Tipo_Intensidad;
                                        
                    List<T_MAE_TIPO_CATEGORIA> l_Tipo_Categoria = new List<T_MAE_TIPO_CATEGORIA>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TIPO_CATEGORIA o_Tipo_Categoria = new T_MAE_TIPO_CATEGORIA();
                        o_Tipo_Categoria.ID_TIPO_CATEGORIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CATEGORIA"]);
                        o_Tipo_Categoria.XID_TIPO_CATEGORIA = CShrapEncryption.EncryptString(dr["ID_TIPO_CATEGORIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Categoria.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Categoria.Add(o_Tipo_Categoria);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA = l_Tipo_Categoria;

                    List<T_MAE_TIPO_VISIBILIDAD> l_Tipo_Visibilidad = new List<T_MAE_TIPO_VISIBILIDAD>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_TIPO_VISIBILIDAD o_Tipo_Visibilidad = new T_MAE_TIPO_VISIBILIDAD();
                        o_Tipo_Visibilidad.ID_TIPO_VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_VISIBILIDAD"]);
                        o_Tipo_Visibilidad.XID_TIPO_VISIBILIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_VISIBILIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Visibilidad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Visibilidad.Add(o_Tipo_Visibilidad);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD = l_Tipo_Visibilidad;

                    List<T_MAE_TIPO_NIEBLA> l_Tipo_Niebla = new List<T_MAE_TIPO_NIEBLA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_NIEBLA o_Tipo_Niebla = new T_MAE_TIPO_NIEBLA();
                        o_Tipo_Niebla.ID_TIPO_NIEBLA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NIEBLA"]);
                        o_Tipo_Niebla.XID_TIPO_NIEBLA = CShrapEncryption.EncryptString(dr["ID_TIPO_NIEBLA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Niebla.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Niebla.Add(o_Tipo_Niebla);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA = l_Tipo_Niebla;

                    List<T_MAE_TIPO_TURBULENCIA> l_Tipo_Turbulencia = new List<T_MAE_TIPO_TURBULENCIA>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_TURBULENCIA o_Tipo_Turbulencia = new T_MAE_TIPO_TURBULENCIA();
                        o_Tipo_Turbulencia.ID_TIPO_TURBULENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_TURBULENCIA"]);
                        o_Tipo_Turbulencia.XID_TIPO_TURBULENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_TURBULENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Turbulencia.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Turbulencia.Add(o_Tipo_Turbulencia);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA = l_Tipo_Turbulencia;

                    List<T_MAE_TIPO_NUBE> l_Tipo_Nube = new List<T_MAE_TIPO_NUBE>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_TIPO_NUBE o_Tipo_Nube = new T_MAE_TIPO_NUBE();
                        o_Tipo_Nube.ID_TIPO_NUBE = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NUBE"]);
                        o_Tipo_Nube.XID_TIPO_NUBE = CShrapEncryption.EncryptString(dr["ID_TIPO_NUBE"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Nube.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Nube.Add(o_Tipo_Nube);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.l_T_MAE_TIPO_NUBE = l_Tipo_Nube;

                    //DATOS AVES

                    List<T_MAE_TAMANO_AVE> l_Tamano = new List<T_MAE_TAMANO_AVE>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_TAMANO_AVE o_Tamano = new T_MAE_TAMANO_AVE();
                        o_Tamano.ID_TAMANO_AVE = DataUtil.ObjectToIntTryParse(dr["ID_TAMANO_AVE"]);
                        o_Tamano.XID_TAMANO_AVE = CShrapEncryption.EncryptString(dr["ID_TAMANO_AVE"].ToString(), VariablesWeb.AuthKey);
                        o_Tamano.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tamano.Add(o_Tamano);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_TAMANO_AVE = l_Tamano;
                                        
                    List<T_MAE_AVE_OBSERVADA> l_Rango_Aves_Obs = new List<T_MAE_AVE_OBSERVADA>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_MAE_AVE_OBSERVADA o_Rango_Obs = new T_MAE_AVE_OBSERVADA();
                        o_Rango_Obs.ID_AVE_OBSERVADA = DataUtil.ObjectToIntTryParse(dr["ID_AVE_OBSERVADA"]);
                        o_Rango_Obs.XID_AVE_OBSERVADA = CShrapEncryption.EncryptString(dr["ID_AVE_OBSERVADA"].ToString(), VariablesWeb.AuthKey);
                        o_Rango_Obs.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Rango_Aves_Obs.Add(o_Rango_Obs);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_AVE_OBSERVADA = l_Rango_Aves_Obs;

                    List<T_MAE_AVE_GOLPEADA> l_Rango_Aves_Golp = new List<T_MAE_AVE_GOLPEADA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_MAE_AVE_GOLPEADA o_Rango = new T_MAE_AVE_GOLPEADA();
                        o_Rango.ID_AVE_GOLPEADA = DataUtil.ObjectToIntTryParse(dr["ID_AVE_GOLPEADA"]);
                        o_Rango.XID_AVE_GOLPEADA = CShrapEncryption.EncryptString(dr["ID_AVE_GOLPEADA"].ToString(), VariablesWeb.AuthKey);
                        o_Rango.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Rango_Aves_Golp.Add(o_Rango);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_AVE_GOLPEADA = l_Rango_Aves_Golp;


                    List<T_MAE_CONSECUENCIA_VUELO> l_Consecuencia = new List<T_MAE_CONSECUENCIA_VUELO>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_MAE_CONSECUENCIA_VUELO o_Consecuencia = new T_MAE_CONSECUENCIA_VUELO();
                        o_Consecuencia.ID_CONSECUENCIA_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_CONSECUENCIA_VUELO"]);
                        o_Consecuencia.XID_CONSECUENCIA_VUELO = CShrapEncryption.EncryptString(dr["ID_CONSECUENCIA_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Consecuencia.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Consecuencia.XID_CONSE_AFECTADA = DataUtil.ObjectToStringTryParse(dr["ID_CONSE_AFECTADA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_CONSE_AFECTADA"].ToString(), VariablesWeb.AuthKey);
                        o_Consecuencia.XID_AFECTACION = CShrapEncryption.EncryptString(dr["ID_AFECTACION"].ToString(), VariablesWeb.AuthKey);
                        o_Consecuencia.DESC_OTRO = dr["DESC_OTRO"].ToString();
                        l_Consecuencia.Add(o_Consecuencia);
                    }
                    o_Suceso_NO.o_T_GENM_AFECTACION.T_MAE_CONSECUENCIA_VUELO = l_Consecuencia;
                    
                    List<T_MAE_PARTE_AERONAVE> l_Parte_Aeronave = new List<T_MAE_PARTE_AERONAVE>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_MAE_PARTE_AERONAVE o_Parte = new T_MAE_PARTE_AERONAVE();
                        o_Parte.ID_PARTE_AERONAVE = DataUtil.ObjectToIntTryParse(dr["ID_PARTE_AERONAVE"]);
                        o_Parte.XID_PARTE_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PARTE_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                        o_Parte.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Parte.XID_AERONAVE_AFECTADA = DataUtil.ObjectToStringTryParse(dr["ID_AERONAVE_AFECTADA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_AERONAVE_AFECTADA"].ToString(), VariablesWeb.AuthKey);
                        o_Parte.XID_AFECTACION = CShrapEncryption.EncryptString(dr["ID_AFECTACION"].ToString(), VariablesWeb.AuthKey);
                        o_Parte.DESC_OTRA_PARTE = dr["DESC_OTRO"].ToString();
                        l_Parte_Aeronave.Add(o_Parte);
                    }
                    o_Suceso_NO.o_T_GENM_AFECTACION.T_MAE_PARTE_AERONAVE = l_Parte_Aeronave;

                    List<T_MAE_ESPECIE_AVE> l_Especie_Ave = new List<T_MAE_ESPECIE_AVE>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
                    {
                        T_MAE_ESPECIE_AVE o_Especie_Ave = new T_MAE_ESPECIE_AVE();
                        o_Especie_Ave.ID_ESPECIE_AVE = DataUtil.ObjectToIntTryParse(dr["ID_ESPECIE_AVE"]);
                        o_Especie_Ave.XID_ESPECIE_AVE = CShrapEncryption.EncryptString(dr["ID_ESPECIE_AVE"].ToString(), VariablesWeb.AuthKey) + '^' + DataUtil.ObjectToStringTryParse(dr["NOMBRE_CIENTIFICO"]);
                        o_Especie_Ave.NOMBRE_COMUN = dr["NOMBRE_COMUN"].ToString();
                        o_Especie_Ave.NOMBRE_CIENTIFICO = dr["NOMBRE_CIENTIFICO"].ToString();
                        l_Especie_Ave.Add(o_Especie_Ave);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_ESPECIE_AVE = l_Especie_Ave;

                    o_Suceso_NO.RAZON_SOCIAL = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
                    o_Suceso_NO.XID_PERSONA_JURIDICA = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].XPERSONAJURIDICA;

                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FLG_MATRICULA_DGAC = true;
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.FLG_DETERMINADO = true;

                    o_Suceso_NO.o_T_GENM_AFECTACION.FLG_TRIP_NOTIFICADA = true;

                    if (o_Suceso_NO.FLG_SUCESO_NO)
                    {
                        foreach (DataRow dr in ds.Tables[17].Rows)
                        {
                            o_Suceso_NO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                            o_Suceso_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                            o_Suceso_NO.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                            o_Suceso_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                            o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dr["LOCALIZACION"]);
                            o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                            o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                            o_Suceso_NO.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                            o_Suceso_NO.XID_NATURALEZA_VUELO = CShrapEncryption.EncryptString(dr["ID_NATURALEZA_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                            o_Suceso_NO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_NOTIFICADOR"]);
                            o_Suceso_NO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FEC_REG"]);
                            o_Suceso_NO.FLG_VALIDA_ENVIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ENVIADO"].ToString().Trim()));
                            o_Suceso_NO.HOUR = DataUtil.ObjectToIntTryParse(o_Suceso_NO.HORA_SUCESO.Split(':')[0].ToString());
                            o_Suceso_NO.MINUTES = DataUtil.ObjectToStringTryParse(o_Suceso_NO.HORA_SUCESO.Split(':')[1].ToString());
                        }

                        foreach (DataRow dr in ds.Tables[18].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.XID_DATOS_AVES_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_AVES_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.DESCRIPCION_AVE = DataUtil.ObjectToStringTryParse(dr["DESC_ESPECIE_AVE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.ID_ESPECIE_AVE = DataUtil.ObjectToIntTryParse(dr["ID_ESPECIE_AVE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.XID_TAMANO_AVE = CShrapEncryption.EncryptString(dr["ID_TAMANO_AVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.XID_AVE_OBSERVADA = CShrapEncryption.EncryptString(dr["ID_AVE_OBSERVADA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.XID_AVE_GOLPEADA = CShrapEncryption.EncryptString(dr["ID_AVE_GOLPEADA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.XID_ESPECIE_AVE = DataUtil.ObjectToIntTryParse(dr["ID_ESPECIE_AVE"]) == 0 ? "" : ( CShrapEncryption.EncryptString(dr["ID_ESPECIE_AVE"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                                + '^' + DataUtil.ObjectToStringTryParse(o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.T_MAE_ESPECIE_AVE.Where(p => p.ID_ESPECIE_AVE == o_Suceso_NO.o_T_GENM_DATOS_AVES_NO.ID_ESPECIE_AVE).FirstOrDefault().NOMBRE_CIENTIFICO));
                        }

                        foreach (DataRow dr in ds.Tables[19].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_AFECTACION.XID_AFECTACION = CShrapEncryption.EncryptString(dr["ID_AFECTACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_AFECTACION.XID_PARTE_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PARTE_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_AFECTACION.ID_PARTE_AERONAVE = DataUtil.ObjectToIntTryParse(dr["ID_PARTE_AERONAVE"]);
                            o_Suceso_NO.o_T_GENM_AFECTACION.FLG_TRIP_NOTIFICADA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_TRIP_NOTIFICADA"].ToString().Trim()));
                            o_Suceso_NO.o_T_GENM_AFECTACION.DESC_PARTE_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_PARTE_AERONAVE"]);

                        }

                        foreach (DataRow dr in ds.Tables[20].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_DATOS_BASICO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_BASICO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FLG_MATRICULA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MATRICULA_DGAC"]));
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(dr["NIVEL_VUELO_ALTITUD"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.PISTA_UTILIZADA = DataUtil.ObjectToStringTryParse(dr["PISTA_UTILIZADA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(dr["NRO_PASAJERO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.RUMBO = DataUtil.ObjectToStringTryParse(dr["RUMBO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.IAS = DataUtil.ObjectToStringTryParse(dr["IAS"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NRO_TRIPULANTE = DataUtil.ObjectToIntTryParse(dr["NRO_TRIPULANTE"]);
                        }

                        foreach (DataRow dr in ds.Tables[21].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.o_T_GENM_DATOS_MOTOR_NO.XID_DATOS_MOTOR_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_MOTOR_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.o_T_GENM_DATOS_MOTOR_NO.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.o_T_GENM_DATOS_MOTOR_NO.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.o_T_GENM_DATOS_MOTOR_NO.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        }

                        foreach (DataRow dr in ds.Tables[22].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_DATOS_AMBIENTALES_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_AMBIENTALES_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(dr["DIRECCION_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB = DataUtil.ObjectToDecimalTryParse(dr["VELOCIDAD_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NUBE = CShrapEncryption.EncryptString(dr["ID_TIPO_NUBE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB = DataUtil.ObjectToDecimalTryParse(dr["ALTITUD_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB = DataUtil.ObjectToStringTryParse(dr["UN_OCTAVO_AMB"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["VISIBILIDAD"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA = DataUtil.ObjectToDecimalTryParse(dr["TEMPERATURA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_PRECIPITACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PRECIPITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_INTENSIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_INTENSIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_ESTADO_PISTA = CShrapEncryption.EncryptString(dr["ID_ESTADO_PISTA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_CATEGORIA = CShrapEncryption.EncryptString(dr["ID_TIPO_CATEGORIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_HELADA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELADA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_TURBULENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_TURBULENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_VISIBILIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_VISIBILIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.XID_TIPO_NIEBLA = CShrapEncryption.EncryptString(dr["ID_TIPO_NIEBLA"].ToString().Trim(), VariablesWeb.AuthKey);
                        }

                        List<T_GEND_ARCHIVO_SSP> l_Archivo = new List<T_GEND_ARCHIVO_SSP>();
                        foreach (DataRow dr in ds.Tables[23].Rows)
                        {
                            T_GEND_ARCHIVO_SSP o_Archivo = new T_GEND_ARCHIVO_SSP();
                            o_Archivo.XID_ARCHIVO_SSP = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SSP"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_SSP"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = l_Archivo;

                        foreach (DataRow dr in ds.Tables[24].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.FLG_DETERMINADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DETERMINADO"]));
                            
                        }
                    }

                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public T_GENM_SUCESO_NO prd_get_datos_nav(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_datos_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Suceso_NO", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Suceso_NO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Empresa);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo);
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar_Aerod", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Titulo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dependencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodomo_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Notificador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                   
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NAV_NO = new T_GENM_DATOS_BASICO_NAV_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_LICENCIA_NO = new T_GENM_DATOS_LICENCIA_NO();
                    o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = new List<T_GEND_ARCHIVO_SSP>();

                    o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO = new T_GENM_NOTIFICADOR_NO();

                    o_Suceso_NO.FLG_SUCESO_NO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Empresa);
                    }
                    o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;

                    List<T_GENM_HABILITACION> l_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Habilitacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_HABILITACION.Add(o_Habilitacion);
                    }
                    o_Suceso_NO.l_T_GENM_HABILITACION = l_GENM_HABILITACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["OACI"]) + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.l_T_MAE_AERODROMO = l_MAE_AERODROMO;                    

                    List<T_MAE_TITULO_SUCESO_NO> l_Titulo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Titulo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Titulo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Titulo_Suceso.XID_TITULO_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_TITULO_SUCESO_NO"].ToString(), VariablesWeb.AuthKey);
                        o_Titulo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Titulo_Suceso.XID_DET_TITULO_SUCESO_NO = DataUtil.ObjectToStringTryParse(dr["ID_DET_TITULO_SUCESO_NO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_DET_TITULO_SUCESO_NO"].ToString(), VariablesWeb.AuthKey);
                        l_Titulo_Suceso.Add(o_Titulo_Suceso);
                    }
                    o_Suceso_NO.l_T_MAE_TITULO_SUCESO_NO = l_Titulo_Suceso;
                                        
                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["OACI"]) + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NAV_NO.T_MAE_AERODROMO = l_Aerodromo;

                    List<T_MAE_TIPO_LICENCIA> l_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_LICENCIA_NO.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;

                    List<T_MAE_DEPENDENCIA_ATS> l_Dependencia = new List<T_MAE_DEPENDENCIA_ATS>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_DEPENDENCIA_ATS o_Dependencia = new T_MAE_DEPENDENCIA_ATS();
                        o_Dependencia.XID_DEPENDENCIA_ATS = CShrapEncryption.EncryptString(dr["ID_DEPENDENCIA_ATS"].ToString(), VariablesWeb.AuthKey);
                        o_Dependencia.ID_DEPENDENCIA_ATS = DataUtil.ObjectToIntTryParse(dr["ID_DEPENDENCIA_ATS"]);
                        o_Dependencia.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"].ToString());
                        l_Dependencia.Add(o_Dependencia);
                    }
                    o_Suceso_NO.l_T_MAE_DEPENDENCIA_ATS = l_Dependencia;

                    o_Suceso_NO.RAZON_SOCIAL = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
                    o_Suceso_NO.XID_PERSONA_JURIDICA = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].XPERSONAJURIDICA;
                    //o_Suceso_NO.XID_GIRO = o_Suceso_NO.l_T_GENM_GIRO[0].XGIRO;
                    //o_Suceso_NO.DESC_GIRO = o_Suceso_NO.l_T_GENM_GIRO[0].DESCRIPCION;

                    o_Suceso_NO.FLG_MATRICULA_DGAC = true;
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NAV_NO.FLG_ORIGEN = true;
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NAV_NO.FLG_DESTINO = true;
                    o_Suceso_NO.o_T_GENM_DATOS_LICENCIA_NO.ID_TIPO_BUSQUEDA = (int)EnumTipoBusqueda.Por_Nombres;

                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.FLG_AERODROMO = VariablesWeb.oT_Genm_Usuario.FLG_AERODROMO;
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.XID_AERODROMO = o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.FLG_AERODROMO ? CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.ID_AERODROMO.ToString(), VariablesWeb.AuthKey) : "";
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.XID_DEPENDENCIA_ATS = o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.FLG_AERODROMO ? CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.ID_DEPENDENCIA_ATS.ToString(), VariablesWeb.AuthKey) : "";
                    o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.CODIGO_DEPENDENCIA = o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.FLG_AERODROMO ? VariablesWeb.oT_Genm_Usuario.CODIGO_DEPENDENCIA : "";

                    o_Suceso_NO.DEPENDENCIA_COD = o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.CODIGO_DEPENDENCIA;

                    if (o_Suceso_NO.FLG_SUCESO_NO)
                    {
                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {
                            o_Suceso_NO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                            o_Suceso_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                            o_Suceso_NO.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                            o_Suceso_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                            o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                            o_Suceso_NO.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                            o_Suceso_NO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                            o_Suceso_NO.OBS_TITULO = DataUtil.ObjectToStringTryParse(dr["OBS_TITULO"]);
                            o_Suceso_NO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_NOTIFICADOR"]);
                            o_Suceso_NO.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                            o_Suceso_NO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FEC_REG"]);
                            o_Suceso_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(dr["FLG_DATA_AIR_PILOT"]) == 0 ? 0 : 1;
                            o_Suceso_NO.FLG_VALIDA_ENVIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ENVIADO"].ToString().Trim()));
                        }

                        foreach (DataRow dr in ds.Tables[8].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.XID_DATOS_AERODROMO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_AERODROMO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.XID_DEPENDENCIA_ATS = CShrapEncryption.EncryptString(dr["ID_DEPENDENCIA_ATS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_AERODROMO_NO.CODIGO_DEPENDENCIA = DataUtil.ObjectToStringTryParse(dr["CODIGO_DEPENDENCIA"]);
                        }

                        List<T_GEND_ARCHIVO_SSP> l_Archivo = new List<T_GEND_ARCHIVO_SSP>();
                        foreach (DataRow dr in ds.Tables[9].Rows)
                        {
                            T_GEND_ARCHIVO_SSP o_Archivo = new T_GEND_ARCHIVO_SSP();
                            o_Archivo.XID_ARCHIVO_SSP = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SSP"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_SSP"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = l_Archivo;

                        foreach (DataRow dr in ds.Tables[10].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.ID_TIPO_DOCU_NOTIFICADOR_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.NOMBRE_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_NOTIFICADOR_NO"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.APELLIDO_PATERNO_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(dr["APE_PAT_NOTIFICADOR_NO"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.APELLIDO_MATERNO_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(dr["APE_MAT_NOTIFICADOR_NO"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.NUMERO_DNI_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DNI_NOTIFICADOR_NO"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.DESC_TIPO_LIC_NOT = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                            o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO.NRO_LIC_NOT = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        }
                    }
                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_ops_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_ops_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suceso_NO", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_TITULO_SUCESO_NO);
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Localizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.LOCALIZACION_POSICION).ToUpper();
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Naturaleza_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_NATURALEZA_VUELO);                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_CIUDAD);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Tipo_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SERVICIO_SSP;
                    cmd.Parameters.Add("In_Desc_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.DESC_TITULO);
                    
                    /*Datos del Notificador*/
                  
                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Ambientales*/
                    cmd.Parameters.Add("In_Xml_Datos_Ambientales", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosAmbientales.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Suceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_insertar_aga_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleVehiculo, XElement xEleTitulo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_aga_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suceso_NO", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Ubicacion_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.ID_UBICACION_SUCESO);
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_FASE_VUELO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Nombre_Explotador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NOMBRE_EXPLOTADOR).ToUpper();
                    cmd.Parameters.Add("In_Flg_Notifica", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_NOTIFICA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Vehiculo*/
                    cmd.Parameters.Add("In_Xml_Vehiculo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleVehiculo.ToString();

                    /*Datos Titulo*/
                    cmd.Parameters.Add("In_Xml_Titulo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTitulo.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Suceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_insertar_ibis_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAves, XElement xEleAfectacion, XElement xEleParteAeronave, XElement xEleConsecuencia, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosAmbientales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_ibis_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suceso_NO", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Obs_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_ADICIONAL);
                    cmd.Parameters.Add("In_Id_Naturaleza_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_NATURALEZA_VUELO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Flg_Determinado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_DETERMINADO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;

                    /*Datos Aves*/
                    cmd.Parameters.Add("In_Xml_Aves", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAves.ToString();

                    /*Datos Afectacion*/
                    cmd.Parameters.Add("In_Xml_Afectacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAfectacion.ToString();

                    cmd.Parameters.Add("In_Xml_Parte_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleParteAeronave.ToString();

                    cmd.Parameters.Add("In_Xml_Consecuencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleConsecuencia.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Motor*/
                    cmd.Parameters.Add("In_Xml_Datos_Motor", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosMotor.ToString();


                    /*Datos Ambientales*/
                    cmd.Parameters.Add("In_Xml_Datos_Ambientales", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosAmbientales.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Suceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_insertar_nav_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAerodromo, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_nav_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suceso_NO", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TITULO_SUCESO_NO;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Obs_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_ADICIONAL);
                    cmd.Parameters.Add("In_Obs_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_TITULO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;
                    //cmd.Parameters.Add("In_Nombre_Supervisor", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NOMBRE_SUPERVISOR);
                    
                    /*Datos del Aerodromo*/
                    cmd.Parameters.Add("In_Xml_Aerodromo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAerodromo.ToString();

                    /*Datos del Notificador*/
                    cmd.Parameters.Add("In_Xml_Notificador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleNotificador.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Suceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_SUCESO_NO prd_get_datos_ids(int Id_Empresa, int Id_Tipo, int Id_Suceso_NO, int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_datos_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Suceso_NO", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Suceso_NO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Empresa);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Giro);
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar_Aerod", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Titulo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pos_Motor_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Posicionhelicespa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipohelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Componente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CodigoAta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_SubCodigoAta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Falla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Situacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Condicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mantenimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Basico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Helicoptero", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Falla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Correctiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Comp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Preventiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Rot_Prin", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Rot_Cola", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Naturaleza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                    o_Suceso_NO.FLG_SUCESO_NO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    
                    o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO = new T_GENM_NOTIFICADOR_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO = new T_GENM_DATOS_MOTOR_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GENM_DATOS_MOTOR_NO = new List<T_GENM_DATOS_MOTOR_NO>();

                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO = new T_GENM_DATOS_HELICE_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GENM_DATOS_HELICE_NO = new List<T_GENM_DATOS_HELICE_NO>();

                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO = new T_GENM_DATOS_HELICOPTERO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_GENM_DATOS_HELICOPTERO_NO = new List<T_GENM_DATOS_HELICOPTERO_NO>();

                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO = new T_GENM_DATOS_ROT_PRIN_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_COLA_NO = new T_GENM_DATOS_ROT_COLA_NO();

                    o_Suceso_NO.o_T_GENM_COMPONENTE_FALLA_NO = new T_GENM_COMPONENTE_FALLA_NO();
                    o_Suceso_NO.o_T_GENM_COMPONENTE_FALLA_NO.l_T_GENM_COMPONENTE_FALLA_NO = new List<T_GENM_COMPONENTE_FALLA_NO>();
                    
                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO = new T_GENM_ACCION_CORRECTIVA_NO();
                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_GEND_COMPO_CORRECTIVA_NO = new List<T_GEND_COMPO_CORRECTIVA_NO>();

                    o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO = new T_GENM_ACCION_PREVENTIVA_NO();

                    o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = new List<T_GEND_ARCHIVO_SSP>();

                    o_Suceso_NO.l_T_GEND_CONDICION_AERONAVE_NO = new List<T_GEND_CONDICION_AERONAVE_NO>();

                    o_Suceso_NO.TITULO_FORMULARIO = Id_Giro == (int)EnumGiro.Id_ExplotadorAereo ? "Formulario IDS - Apéndice U" : (Id_Giro == (int)EnumGiro.Id_OMA ? "Formulario IDS - OMA - Apéndice 8" : "Formulario IDS");

                    o_Suceso_NO.o_T_GENM_NATURALEZA_NO = new T_GENM_NATURALEZA_NO();

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_Empresa);
                    }
                    o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;

                    List<T_GENM_HABILITACION> l_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Habilitacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_HABILITACION.Add(o_Habilitacion);
                    }
                    o_Suceso_NO.l_T_GENM_HABILITACION = l_GENM_HABILITACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.l_T_MAE_AERODROMO = l_MAE_AERODROMO;
                                  
                    //Datos de la Aeronave
                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Aerodromo.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_MAE_AERODROMO = l_Aerodromo;
                    
                    List<T_MAE_TITULO_SUCESO_NO> l_Titulo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Titulo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Titulo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Titulo_Suceso.XID_TITULO_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_TITULO_SUCESO_NO"].ToString(), VariablesWeb.AuthKey);
                        o_Titulo_Suceso.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Titulo_Suceso.Add(o_Titulo_Suceso);
                    }
                    o_Suceso_NO.l_T_MAE_TITULO_SUCESO_NO = l_Titulo_Suceso;

                    //Motor
                    
                    List<T_GEND_POSICION_MOTOR_PA> l_Posicion_Motor = new List<T_GEND_POSICION_MOTOR_PA>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GEND_POSICION_MOTOR_PA o_TGEND_POSICIONMOTORPA = new T_GEND_POSICION_MOTOR_PA();
                        o_TGEND_POSICIONMOTORPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONMOTORPA.XPOSICIONMOTORPA = CShrapEncryption.EncryptString(dr["ID_POSICION_MOTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONMOTORPA.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString().Trim());
                        o_TGEND_POSICIONMOTORPA.DESCRIPCION_POSICION = dr["DESCRIPCION"].ToString().Trim();
                        l_Posicion_Motor.Add(o_TGEND_POSICIONMOTORPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GEND_POSICION_MOTOR_PA = l_Posicion_Motor;

                    //Helice
                    
                    List<T_GEND_POSICION_HELICES_PA> l_Posicion_Helice = new List<T_GEND_POSICION_HELICES_PA>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GEND_POSICION_HELICES_PA o_TGEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();                        
                        o_TGEND_POSICIONHELICESPA.XPOSICIONHELICESPA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONHELICESPA.ID_POSICION_HELICES_PA = Convert.ToInt32(dr["ID_POSICION_HELICES_PA"].ToString().Trim());
                        l_Posicion_Helice.Add(o_TGEND_POSICIONHELICESPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GEND_POSICION_HELICES_PA = l_Posicion_Helice;

                    //Helicoptero
                    
                    List<T_MAE_TIPO_HELICOPTERO_PA> l_Tipo_helicoptero = new List<T_MAE_TIPO_HELICOPTERO_PA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                        o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOHELICOPTEROPA.ID_TIPO_HELICOPTERO_PA = Convert.ToInt32(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim());
                        l_Tipo_helicoptero.Add(o_TMAE_TIPOHELICOPTEROPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_MAE_TIPO_HELICOPTERO_PA = l_Tipo_helicoptero;

                    List<T_MAE_COMPONENTE_PARTE_IDS> l_MAE_COMPONENTE_PARTE_IDS = new List<T_MAE_COMPONENTE_PARTE_IDS>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_COMPONENTE_PARTE_IDS o_MAE_COMPONENTE_PARTE_IDS = new T_MAE_COMPONENTE_PARTE_IDS();
                        o_MAE_COMPONENTE_PARTE_IDS.ID_COMPONENTE_PARTE_IDS = Convert.ToInt32(dr["ID_COMPONENTE_PARTE_IDS"].ToString().Trim());
                        o_MAE_COMPONENTE_PARTE_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_COMPONENTE_PARTE_IDS.XID_COMPONENTE_PARTE_IDS = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_PARTE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_COMPONENTE_PARTE_IDS.Add(o_MAE_COMPONENTE_PARTE_IDS);
                    }
                    o_Suceso_NO.o_T_GENM_COMPONENTE_FALLA_NO.l_T_MAE_COMPONENTE_PARTE_IDS = l_MAE_COMPONENTE_PARTE_IDS;

                    List<T_MAE_CODIGO_ATA> l_MAE_CODIGO_ATA = new List<T_MAE_CODIGO_ATA>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_CODIGO_ATA o_TMAE_CODIGO_ATA = new T_MAE_CODIGO_ATA();
                        o_TMAE_CODIGO_ATA.XID_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_CODIGO_ATA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_CODIGO_ATA.CODIGO = dr["CODIGO_ATA"].ToString().Trim();
                        l_MAE_CODIGO_ATA.Add(o_TMAE_CODIGO_ATA);
                    }
                    o_Suceso_NO.o_T_GENM_NATURALEZA_NO.l_T_MAE_CODIGO_ATA = l_MAE_CODIGO_ATA;
                    o_Suceso_NO.o_T_GENM_COMPONENTE_FALLA_NO.l_T_MAE_CODIGO_ATA = l_MAE_CODIGO_ATA;

                    List<T_MAE_SUB_CODIGO_ATA> l_MAE_SUB_CODIGO_ATA = new List<T_MAE_SUB_CODIGO_ATA>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_SUB_CODIGO_ATA o_TMAE_SUB_CODIGO_ATA = new T_MAE_SUB_CODIGO_ATA();
                        o_TMAE_SUB_CODIGO_ATA.XID_SUB_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_SUB_CODIGO_ATA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_SUB_CODIGO_ATA.SUB_CODIGO = dr["SUB_CODIGO_ATA"].ToString().Trim();
                        o_TMAE_SUB_CODIGO_ATA.XID_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_CODIGO_ATA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_SUB_CODIGO_ATA.Add(o_TMAE_SUB_CODIGO_ATA);
                    }
                    o_Suceso_NO.o_T_GENM_COMPONENTE_FALLA_NO.l_T_MAE_SUB_CODIGO_ATA = l_MAE_SUB_CODIGO_ATA;

                    List<T_MAE_CAUSA_FALLO_IDS> l_MAE_CAUSA_FALLO_IDS = new List<T_MAE_CAUSA_FALLO_IDS>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_CAUSA_FALLO_IDS o_MAE_CAUSA_FALLO_IDS = new T_MAE_CAUSA_FALLO_IDS();
                        o_MAE_CAUSA_FALLO_IDS.ID_CAUSA_FALLO_IDS = Convert.ToInt32(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim());
                        o_MAE_CAUSA_FALLO_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_CAUSA_FALLO_IDS.XID_CAUSA_FALLO_IDS = CShrapEncryption.EncryptString(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_CAUSA_FALLO_IDS.Add(o_MAE_CAUSA_FALLO_IDS);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_CAUSA_FALLO_IDS = l_MAE_CAUSA_FALLO_IDS;

                    List<T_MAE_SITUACION_IDS> l_MAE_SITUACION_IDS = new List<T_MAE_SITUACION_IDS>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_MAE_SITUACION_IDS o_MAE_SITUACION_IDS = new T_MAE_SITUACION_IDS();
                        o_MAE_SITUACION_IDS.ID_SITUACION_IDS = Convert.ToInt32(dr["ID_SITUACION_IDS"].ToString().Trim());
                        o_MAE_SITUACION_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_SITUACION_IDS.XID_SITUACION_IDS = CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_SITUACION_IDS.Add(o_MAE_SITUACION_IDS);
                    }
                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_SITUACION_IDS = l_MAE_SITUACION_IDS;

                    List<T_MAE_CARGO_IDS> l_MAE_CARGO_IDS = new List<T_MAE_CARGO_IDS>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_MAE_CARGO_IDS o_MAE_CARGO_IDS = new T_MAE_CARGO_IDS();
                        o_MAE_CARGO_IDS.ID_CARGO_IDS = Convert.ToInt32(dr["ID_CARGO_IDS"].ToString().Trim());
                        o_MAE_CARGO_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_CARGO_IDS.XID_CARGO_IDS = CShrapEncryption.EncryptString(dr["ID_CARGO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_CARGO_IDS.Add(o_MAE_CARGO_IDS);
                    }
                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_CARGO_IDS = l_MAE_CARGO_IDS;

                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_COMPONENTE_PARTE_IDS = l_MAE_COMPONENTE_PARTE_IDS;

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA_CORRECTIVA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + dr["NRO_CERTIFICADO"].ToString().Trim();
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA_CORRECTIVA.Add(o_TGENM_PERSONA_JURIDICA);
                    }
                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA_CORRECTIVA;

                    List<T_GEND_CONDICION_AERONAVE_NO> l_MAE_CONDICION_NO = new List<T_GEND_CONDICION_AERONAVE_NO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GEND_CONDICION_AERONAVE_NO o_MAE_CONDICION_NO = new T_GEND_CONDICION_AERONAVE_NO();
                        o_MAE_CONDICION_NO.XID_CONDICION_AERONAVE_NO = ((DataUtil.ObjectToStringTryParse(dr["ID_CONDICION_AERONAVE_NO"]).Trim().Equals(string.Empty)) ? string.Empty : (CShrapEncryption.EncryptString(dr["ID_CONDICION_AERONAVE_NO"].ToString().Trim(), VariablesWeb.AuthKey)));
                        o_MAE_CONDICION_NO.XID_SITUACION_IDS = ((DataUtil.ObjectToStringTryParse(dr["ID_SITUACION_IDS"]).Trim().Equals(string.Empty)) ? string.Empty : (CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey)));
                        o_MAE_CONDICION_NO.XID_CONDICION_IDS = CShrapEncryption.EncryptString(dr["ID_CONDICION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_CONDICION_NO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();

                        l_MAE_CONDICION_NO.Add(o_MAE_CONDICION_NO);
                    }
                    o_Suceso_NO.l_T_GEND_CONDICION_AERONAVE_NO = l_MAE_CONDICION_NO;

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Fase_Vuelo.XID_FASE_SUCESO = DataUtil.ObjectToStringTryParse(dr["ID_FASE_SUCESO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_FASE_SUCESO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESC_FASE_SUCESO = dr["DESC_FASE_SUCESO"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;

                    List<T_MAE_TIPO_LICENCIA> l_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;
                    o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;

                    List<T_MAE_FASE_MANTENIMIENTO> l_Fase_Mantenimiento = new List<T_MAE_FASE_MANTENIMIENTO>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_FASE_MANTENIMIENTO o_Fase_Vuelo = new T_MAE_FASE_MANTENIMIENTO();
                        o_Fase_Vuelo.ID_FASE_MANTENIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_MANTENIMIENTO"]);
                        o_Fase_Vuelo.XID_FASE_MANTENIMIENTO = CShrapEncryption.EncryptString(dr["ID_FASE_MANTENIMIENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Mantenimiento.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_MANTENIMIENTO = l_Fase_Mantenimiento;
                    
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_SITUACION_IDS = l_MAE_SITUACION_IDS;

                    o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.l_T_MAE_CARGO_IDS = l_MAE_CARGO_IDS;
                    o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA_CORRECTIVA;
                    o_Suceso_NO.l_T_MAE_SITUACION_IDS = l_MAE_SITUACION_IDS;

                    o_Suceso_NO.RAZON_SOCIAL = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
                    o_Suceso_NO.XID_PERSONA_JURIDICA = o_Suceso_NO.l_T_GENM_PERSONA_JURIDICA[0].XPERSONAJURIDICA;

                    o_Suceso_NO.FLG_MATRICULA_DGAC = true;

                    if (o_Suceso_NO.FLG_SUCESO_NO)
                    {
                        foreach (DataRow dr in ds.Tables[20].Rows)
                        {
                            o_Suceso_NO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                            o_Suceso_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                            o_Suceso_NO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                            o_Suceso_NO.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                            o_Suceso_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                            //o_Suceso_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                            o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dr["LOCALIZACION"]);
                            o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                            o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                            o_Suceso_NO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                            o_Suceso_NO.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                            o_Suceso_NO.TITULO_FORMULARIO = o_Suceso_NO.ID_GIRO == (int)EnumGiro.Id_ExplotadorAereo ? "Formulario IDS - Apéndice U" : (o_Suceso_NO.ID_GIRO == (int)EnumGiro.Id_OMA ? "Formulario IDS - OMA - Apéndice 8" : "Formulario IDS");
                            o_Suceso_NO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_NOTIFICADOR"]);
                            o_Suceso_NO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FEC_REG"]);
                            o_Suceso_NO.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["OBS_TITULO"]);
                            o_Suceso_NO.FLG_VALIDA_ENVIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ENVIADO"].ToString().Trim()));
                            o_Suceso_NO.HOUR = DataUtil.ObjectToIntTryParse(o_Suceso_NO.HORA_SUCESO.Split(':')[0].ToString());
                            o_Suceso_NO.MINUTES = DataUtil.ObjectToStringTryParse(o_Suceso_NO.HORA_SUCESO.Split(':')[1].ToString());
                        }

                        foreach (DataRow dr in ds.Tables[21].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_DATOS_BASICO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_BASICO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            //o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            //o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_CAUSA_FALLO_IDS = CShrapEncryption.EncryptString(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_PROCEDIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_PROCEDIMIENTO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_HORA = DataUtil.ObjectToIntTryParse(dr["TSLMC_HORA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_CICLO = DataUtil.ObjectToIntTryParse(dr["TSLMC_CICLO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_CICLO = DataUtil.ObjectToIntTryParse(dr["TSN_CICLO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSLMC_MINUTO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FASE_MANTENIMIENTO = CShrapEncryption.EncryptString(dr["ID_FASE_MANTENIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_FASE_MANTENIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_MANTENIMIENTO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_FASE_MANTENIMIENTO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_MANTENIMIENTO"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FLG_MATRICULA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MATRICULA_DGAC"]));
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_CAUSA_FALLO_IDS = DataUtil.ObjectToIntTryParse(dr["ID_CAUSA_FALLO_IDS"]);
                            o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_CAUSA_FALLO = DataUtil.ObjectToStringTryParse(dr["DESC_CAUSA_FALLO"]);
                            
                        }

                        o_Suceso_NO.FLG_MATRICULA_DGAC = o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FLG_MATRICULA_DGAC;

                        List<T_GENM_DATOS_MOTOR_NO> l_Datos_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                        foreach (DataRow dr in ds.Tables[22].Rows)
                        {
                            T_GENM_DATOS_MOTOR_NO o_Motor = new T_GENM_DATOS_MOTOR_NO();
                            o_Motor.XID_DATOS_MOTOR_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_MOTOR_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Motor.ID_POSICION_MOTOR_PA = DataUtil.ObjectToIntTryParse(dr["ID_POSICION_MOTOR_PA"]);
                            o_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Motor.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Motor.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Motor.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                            o_Motor.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Motor.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            o_Motor.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                            l_Datos_Motor.Add(o_Motor);
                        }
                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GENM_DATOS_MOTOR_NO = l_Datos_Motor;

                        List<T_GENM_DATOS_HELICE_NO> l_Datos_Helice = new List<T_GENM_DATOS_HELICE_NO>();
                        foreach (DataRow dr in ds.Tables[23].Rows)
                        {
                            T_GENM_DATOS_HELICE_NO o_Helice = new T_GENM_DATOS_HELICE_NO();
                            o_Helice.XID_DATOS_HELICE_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_HELICE_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Helice.ID_POSICION_HELICES_PA = DataUtil.ObjectToIntTryParse(dr["ID_POSICION_HELICES_PA"]);
                            o_Helice.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Helice.DESC_FABRICANTE_HEL = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Helice.DESC_MODELO_HEL = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Helice.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Helice.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Helice.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                            o_Helice.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Helice.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            o_Helice.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                            l_Datos_Helice.Add(o_Helice);
                        }
                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GENM_DATOS_HELICE_NO = l_Datos_Helice;

                        List<T_GENM_DATOS_HELICOPTERO_NO> l_Datos_Helicoptero = new List<T_GENM_DATOS_HELICOPTERO_NO>();
                        foreach (DataRow dr in ds.Tables[24].Rows)
                        {
                            T_GENM_DATOS_HELICOPTERO_NO o_Helicoptero = new T_GENM_DATOS_HELICOPTERO_NO();
                            o_Helicoptero.XID_DATOS_HELICOPTERO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_HELICOPTERO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Helicoptero.ID_TIPO_HELICOPTERO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_HELICOPTERO_PA"]);
                            o_Helicoptero.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Helicoptero.DESC_FABRICANTE_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Helicoptero.DESC_MODELO_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Helicoptero.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Helicoptero.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Helicoptero.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                            o_Helicoptero.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Helicoptero.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            o_Helicoptero.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                            l_Datos_Helicoptero.Add(o_Helicoptero);
                        }
                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_GENM_DATOS_HELICOPTERO_NO = l_Datos_Helicoptero;

                        List<T_GENM_COMPONENTE_FALLA_NO> l_Datos_Falla = new List<T_GENM_COMPONENTE_FALLA_NO>();
                        foreach (DataRow dr in ds.Tables[25].Rows)
                        {
                            T_GENM_COMPONENTE_FALLA_NO o_Falla = new T_GENM_COMPONENTE_FALLA_NO();
                            o_Falla.XID_COMPONENTE_FALLA_NO = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_FALLA_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Falla.XID_CODIGO_ATA = "";
                            o_Falla.XID_SUB_CODIGO_ATA = "";
                            o_Falla.XID_COMPONENTE_PARTE_IDS = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_PARTE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Falla.SISTEMA = "";
                            o_Falla.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                            o_Falla.FABRICANTE = DataUtil.ObjectToStringTryParse(dr["FABRICANTE"]);
                            o_Falla.MODELO = DataUtil.ObjectToStringTryParse(dr["MODELO"]);
                            o_Falla.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Falla.NUMERO_PARTE = DataUtil.ObjectToStringTryParse(dr["NUMERO_PARTE"]);
                            o_Falla.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Falla.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Falla.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Falla.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            l_Datos_Falla.Add(o_Falla);
                        }
                        o_Suceso_NO.o_T_GENM_COMPONENTE_FALLA_NO.l_T_GENM_COMPONENTE_FALLA_NO = l_Datos_Falla;

                        foreach (DataRow dr in ds.Tables[26].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.XID_ACCION_CORRECTIVA_NO = CShrapEncryption.EncryptString(dr["ID_ACCION_CORRECTIVA_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.XID_CARGO_IDS = CShrapEncryption.EncryptString(dr["ID_CARGO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.XID_SITUACION_IDS = CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.NUM_LICENCIA_CORREC = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["CERTIFICADO"]);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.DOCUMENTO_REFERENCIA = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_REFERENCIA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.OBS_CORRECTIVA = DataUtil.ObjectToStringTryParse(dr["OBS_CORRECTIVA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                                             + "^" + dr["NRO"].ToString().Trim();
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.XID_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LICENCIA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.XID_PERSONAL_AERONAUTICO = DataUtil.ObjectToStringTryParse(dr["ID_PERSONAL_AERONAUTICO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        }

                        List<T_GEND_COMPO_CORRECTIVA_NO> l_Datos_Componente = new List<T_GEND_COMPO_CORRECTIVA_NO>();
                        foreach (DataRow dr in ds.Tables[27].Rows)
                        {
                            T_GEND_COMPO_CORRECTIVA_NO o_Componente = new T_GEND_COMPO_CORRECTIVA_NO();
                            o_Componente.XID_COMPO_CORRECTIVA_NO = CShrapEncryption.EncryptString(dr["ID_COMPO_CORRECTIVA_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Componente.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                            o_Componente.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Componente.NUMERO_PARTE = DataUtil.ObjectToStringTryParse(dr["NUMERO_PARTE"]);
                            o_Componente.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Componente.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Componente.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Componente.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            o_Componente.FABRICANTE = DataUtil.ObjectToStringTryParse(dr["FABRICANTE"]);
                            o_Componente.MODELO = DataUtil.ObjectToStringTryParse(dr["MODELO"]);
                            o_Componente.XID_COMPONENTE_PARTE_IDS = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_PARTE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                            l_Datos_Componente.Add(o_Componente);
                        }
                        o_Suceso_NO.o_T_GENM_ACCION_CORRECTIVA_NO.l_T_GEND_COMPO_CORRECTIVA_NO = l_Datos_Componente;

                        foreach (DataRow dr in ds.Tables[28].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.XID_ACCION_PREVENTIVA_NO = CShrapEncryption.EncryptString(dr["ID_ACCION_PREVENTIVA_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.XID_CARGO_IDS = CShrapEncryption.EncryptString(dr["ID_CARGO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.NUM_LICENCIA_PREVEN = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["CERTIFICADO"]);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.OBS_PREVENTIVA = DataUtil.ObjectToStringTryParse(dr["OBS_PREVENTIVA"]);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.XID_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LICENCIA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.XID_PERSONAL_AERONAUTICO = DataUtil.ObjectToStringTryParse(dr["ID_PERSONAL_AERONAUTICO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_ACCION_PREVENTIVA_NO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                                                + "^" + dr["NRO"].ToString().Trim();
                        }

                        List<T_GEND_ARCHIVO_SSP> l_Archivo = new List<T_GEND_ARCHIVO_SSP>();
                        foreach (DataRow dr in ds.Tables[29].Rows)
                        {
                            T_GEND_ARCHIVO_SSP o_Archivo = new T_GEND_ARCHIVO_SSP();
                            o_Archivo.XID_ARCHIVO_SSP = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_SSP"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_SSP"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Suceso_NO.l_T_GEND_ARCHIVO_SSP = l_Archivo;

                        List<T_GENM_DATOS_ROT_PRIN_NO> l_Datos_Rotor_Principal = new List<T_GENM_DATOS_ROT_PRIN_NO>();
                        foreach (DataRow dr in ds.Tables[30].Rows)
                        {
                            T_GENM_DATOS_ROT_PRIN_NO o_Rotor_Principal = new T_GENM_DATOS_ROT_PRIN_NO();
                            o_Rotor_Principal.XID_DATOS_ROT_PRIN_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_ROT_PRIN_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Rotor_Principal.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Rotor_Principal.DESC_FABRICANTE_RP = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Rotor_Principal.DESC_MODELO_RP = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Rotor_Principal.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Rotor_Principal.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Rotor_Principal.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                            o_Rotor_Principal.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Rotor_Principal.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            o_Rotor_Principal.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                            l_Datos_Rotor_Principal.Add(o_Rotor_Principal);
                        }
                        o_Suceso_NO.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO.l_T_GENM_DATOS_ROT_PRIN_NO = l_Datos_Rotor_Principal;

                        List<T_GENM_DATOS_ROT_COLA_NO> l_Datos_Rotor_Cola = new List<T_GENM_DATOS_ROT_COLA_NO>();
                        foreach (DataRow dr in ds.Tables[31].Rows)
                        {
                            T_GENM_DATOS_ROT_COLA_NO o_Rotor_Cola = new T_GENM_DATOS_ROT_COLA_NO();
                            o_Rotor_Cola.XID_DATOS_ROT_COLA_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_ROT_COLA_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Rotor_Cola.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                            o_Rotor_Cola.DESC_FABRICANTE_RC = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Rotor_Cola.DESC_MODELO_RC = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Rotor_Cola.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                            o_Rotor_Cola.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                            o_Rotor_Cola.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                            o_Rotor_Cola.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                            o_Rotor_Cola.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                            o_Rotor_Cola.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                            l_Datos_Rotor_Cola.Add(o_Rotor_Cola);
                        }
                        o_Suceso_NO.o_T_GENM_DATOS_ROTOR_COLA_NO.l_T_GENM_DATOS_ROT_COLA_NO = l_Datos_Rotor_Cola;

                        foreach (DataRow dr in ds.Tables[32].Rows)
                        {
                            o_Suceso_NO.o_T_GENM_NATURALEZA_NO.XID_NATURALEZA_NO = CShrapEncryption.EncryptString(dr["ID_NATURALEZA_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_NATURALEZA_NO.XID_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_CODIGO_ATA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Suceso_NO.o_T_GENM_NATURALEZA_NO.SISTEMA = DataUtil.ObjectToStringTryParse(dr["SISTEMA"]);
                            
                        }
                        
                    }

                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public bool prd_validando_tablas(string NOMBRE_TABLA, string NOMBRE_CAMPO, int VALOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_validando_tablas", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Tabla", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_TABLA.ToString().Trim();
                    cmd.Parameters.Add("In_Columna_Tabla", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_CAMPO.ToString().Trim();
                    cmd.Parameters.Add("In_Valor", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(VALOR);
                    cmd.Parameters.Add("Out_Cur_Tabla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        public T_GENM_SUCESO_NO prd_get_data_archivo(int Id_Persona_Juridica, int Id_Tipo_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_data_archivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);                    
                    cmd.Parameters.Add("Out_Cur_Titulo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Nube", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Precipita", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Intensidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Pista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Visibilidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Niebla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Helada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Turbulencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();

                    //Datos Suceso
                    List<T_MAE_TITULO_SUCESO_NO> l_Titulo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Titulo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Titulo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);                        
                        o_Titulo_Suceso.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Titulo_Suceso.Add(o_Titulo_Suceso);
                    }
                    o_Suceso_NO.l_T_MAE_TITULO_SUCESO_NO = l_Titulo_Suceso;
                    
                    List<T_GENM_HABILITACION> l_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HABILITACION o_Habilitacion = new T_GENM_HABILITACION();
                        o_Habilitacion.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);                        
                        o_Habilitacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_GENM_HABILITACION.Add(o_Habilitacion);
                    }
                    o_Suceso_NO.l_T_GENM_HABILITACION = l_GENM_HABILITACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);                        
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.l_T_MAE_AERODROMO = l_MAE_AERODROMO;

                    //Datos Basico
                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Aeronave.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;

                    //Datos Ambientales

                    List<T_MAE_TIPO_NUBE> l_Tipo_Nube = new List<T_MAE_TIPO_NUBE>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_NUBE o_Tipo_Nube = new T_MAE_TIPO_NUBE();
                        o_Tipo_Nube.ID_TIPO_NUBE = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NUBE"]);                        
                        o_Tipo_Nube.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Nube.Add(o_Tipo_Nube);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.l_T_MAE_TIPO_NUBE = l_Tipo_Nube;

                    List<T_MAE_TIPO_PRECIPITACION> l_Tipo_Precipitacion = new List<T_MAE_TIPO_PRECIPITACION>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_PRECIPITACION o_Tipo_Precipitacion = new T_MAE_TIPO_PRECIPITACION();
                        o_Tipo_Precipitacion.ID_TIPO_PRECIPITACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRECIPITACION"]);                        
                        o_Tipo_Precipitacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Precipitacion.Add(o_Tipo_Precipitacion);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION = l_Tipo_Precipitacion;

                    List<T_MAE_TIPO_INTENSIDAD> l_Tipo_Intensidad = new List<T_MAE_TIPO_INTENSIDAD>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TIPO_INTENSIDAD o_Tipo_Intensidad = new T_MAE_TIPO_INTENSIDAD();
                        o_Tipo_Intensidad.ID_TIPO_INTENSIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INTENSIDAD"]);                        
                        o_Tipo_Intensidad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Intensidad.Add(o_Tipo_Intensidad);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD = l_Tipo_Intensidad;

                    List<T_MAE_ESTADO_PISTA> l_Estado_Pista = new List<T_MAE_ESTADO_PISTA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_ESTADO_PISTA o_Estado_Pista = new T_MAE_ESTADO_PISTA();
                        o_Estado_Pista.ID_ESTADO_PISTA = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PISTA"]);                        
                        o_Estado_Pista.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Estado_Pista.Add(o_Estado_Pista);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_ESTADO_PISTA = l_Estado_Pista;

                    List<T_MAE_TIPO_CATEGORIA> l_Tipo_Categoria = new List<T_MAE_TIPO_CATEGORIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_CATEGORIA o_Tipo_Categoria = new T_MAE_TIPO_CATEGORIA();
                        o_Tipo_Categoria.ID_TIPO_CATEGORIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CATEGORIA"]);                        
                        o_Tipo_Categoria.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Categoria.Add(o_Tipo_Categoria);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA = l_Tipo_Categoria;

                    List<T_MAE_TIPO_VISIBILIDAD> l_Tipo_Visibilidad = new List<T_MAE_TIPO_VISIBILIDAD>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_VISIBILIDAD o_Tipo_Visibilidad = new T_MAE_TIPO_VISIBILIDAD();
                        o_Tipo_Visibilidad.ID_TIPO_VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_VISIBILIDAD"]);                        
                        o_Tipo_Visibilidad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Visibilidad.Add(o_Tipo_Visibilidad);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD = l_Tipo_Visibilidad;

                    List<T_MAE_TIPO_NIEBLA> l_Tipo_Niebla = new List<T_MAE_TIPO_NIEBLA>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_TIPO_NIEBLA o_Tipo_Niebla = new T_MAE_TIPO_NIEBLA();
                        o_Tipo_Niebla.ID_TIPO_NIEBLA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_NIEBLA"]);                        
                        o_Tipo_Niebla.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Niebla.Add(o_Tipo_Niebla);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA = l_Tipo_Niebla;

                    List<T_MAE_TIPO_HELADA> l_Tipo_Helada = new List<T_MAE_TIPO_HELADA>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_TIPO_HELADA o_Tipo_Helada = new T_MAE_TIPO_HELADA();
                        o_Tipo_Helada.ID_TIPO_HELADA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_HELADA"]);                        
                        o_Tipo_Helada.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Helada.Add(o_Tipo_Helada);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_HELADA = l_Tipo_Helada;

                    List<T_MAE_TIPO_TURBULENCIA> l_Tipo_Turbulencia = new List<T_MAE_TIPO_TURBULENCIA>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_MAE_TIPO_TURBULENCIA o_Tipo_Turbulencia = new T_MAE_TIPO_TURBULENCIA();
                        o_Tipo_Turbulencia.ID_TIPO_TURBULENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_TURBULENCIA"]);                        
                        o_Tipo_Turbulencia.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Turbulencia.Add(o_Tipo_Turbulencia);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA = l_Tipo_Turbulencia;

                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_datos_ops(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_datos_ops", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Suceso", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_TITULO_SUCESO_NO);
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);                    
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Localizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.LOCALIZACION_POSICION).ToUpper();
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Naturaleza_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_NATURALEZA_VUELO);                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO;
                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Ambientales*/
                    cmd.Parameters.Add("In_Xml_Datos_Ambientales", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosAmbientales.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("listaSuceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }

        }
        public List<T_GENM_SUCESO_NO> prd_pag_suceso_no(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_pag_suceso_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_NO> SucesoNO = new List<T_GENM_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();                        
                        o_SucesoNO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        o_SucesoNO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_SucesoNO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_SucesoNO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        o_SucesoNO.FECHA_ENVIADO = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO"]);
                        o_SucesoNO.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_SucesoNO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_SucesoNO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_SucesoNO.NRO_MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]).TrimStart('/');
                        o_SucesoNO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]).TrimStart('/');
                        o_SucesoNO.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        SucesoNO.Add(o_SucesoNO);
                    }

                    cn.Close();
                    return SucesoNO;
                }
            }
        }
        public Dictionary<string, object> prd_update_ops_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_ops_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_TITULO_SUCESO_NO);
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Localizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.LOCALIZACION_POSICION).ToUpper();
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Naturaleza_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_NATURALEZA_VUELO);                    
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_CIUDAD);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Tipo_Servicio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_TIPO_SERVICIO_SSP);
                    cmd.Parameters.Add("In_Desc_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.DESC_TITULO);
                    
                    /*Datos del Notificador*/
                    
                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Ambientales*/
                    cmd.Parameters.Add("In_Xml_Datos_Ambientales", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosAmbientales.ToString();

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
        public bool prd_valida_matricula(string Matricula, int Id_Persona_Juridica, string Flg_Condicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_valida_matricula", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Matricula);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Flg_Condicion", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flg_Condicion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_listar_empresa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_SUCESO_NO> prd_rpt_suceso_no(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_rpt_suceso_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_NO> SucesoNO = new List<T_GENM_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();
                        o_SucesoNO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        o_SucesoNO.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["DESC_TITULO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.DESC_RAP = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                        o_SucesoNO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dr["LOCALIZACION"]);
                        o_SucesoNO.LUGAR = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_SucesoNO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_SucesoNO.DESC_TIPO_SERVICIO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SERVICIO"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);

                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.DESC_AERODROMO_ORIGEN = DataUtil.ObjectToStringTryParse(dr["LUGAR_ORIGEN"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.DESC_AERODROMO_DESTINO = DataUtil.ObjectToStringTryParse(dr["LUGAR_DESTINO"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.RUMBO = DataUtil.ObjectToStringTryParse(dr["RUMBO"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.VELOCIDAD = DataUtil.ObjectToDecimalTryParse(dr["VELOCIDAD"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(dr["NIVEL_VUELO_ALTITUD"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.IAS = DataUtil.ObjectToStringTryParse(dr["IAS"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.EDTOPS = DataUtil.ObjectToStringTryParse(dr["EDTOPS"]);
                        o_SucesoNO.o_T_GENM_DATOS_BASICO_NO.FIR = DataUtil.ObjectToStringTryParse(dr["FIR"]);

                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(dr["DIRECCION_AMB"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB = DataUtil.ObjectToDecimalTryParse(dr["VELOCIDAD_AMB"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_NUBE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_NUBE"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB = DataUtil.ObjectToDecimalTryParse(dr["ALTITUD_AMB"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_PREIPITACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PREIPITACION"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_INTENSIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INTENSIDAD"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_ESTADO_PISTA = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_PISTA"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_CATEGORIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CATEGORIA"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["VISIBILIDAD"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_VISIBILIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_VISIBILIDAD"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_NIEBLA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_NIEBLA"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_HELADA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_HELADA"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_TURBULENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_TURBULENCIA"]);
                        o_SucesoNO.o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA = DataUtil.ObjectToDecimalTryParse(dr["TEMPERATURA"]);

                        SucesoNO.Add(o_SucesoNO);
                       

                    }

                    if (tiporeporte)
                    {
                        SucesoNO = SucesoNO.Where(p => p.FLG_ENVIADO == 1).ToList();
                    }

                    cn.Close();
                    return SucesoNO;
                }
            }
        }
        public Dictionary<string, object> prd_baja_suceso_no(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_baja_suceso_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Suceso.FEC_ACT;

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

        public T_GENM_SUCESO_NO prd_get_parque_aero_no(string Id_Aeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_parque_aero_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(Id_Aeronave).Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Id_Aeronave, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motor_Aero_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pos_Motor_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Posicionhelicespa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Tipohelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Situacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mantenimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO = new T_GENM_DATOS_MOTOR_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO = new T_GENM_DATOS_HELICE_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO = new T_GENM_DATOS_HELICOPTERO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO = new T_GENM_DATOS_ROT_PRIN_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_COLA_NO = new T_GENM_DATOS_ROT_COLA_NO(); 
                    /**/
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO.l_T_GENM_DATOS_ROT_PRIN_NO = new List<T_GENM_DATOS_ROT_PRIN_NO>();
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_COLA_NO.l_T_GENM_DATOS_ROT_COLA_NO = new List<T_GENM_DATOS_ROT_COLA_NO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        
                    }

                    //Motor

                    List<T_GENM_DATOS_MOTOR_NO> l_Datos_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DATOS_MOTOR_NO o_Motor = new T_GENM_DATOS_MOTOR_NO();
                        o_Motor.XID_DATOS_MOTOR_NO = "";
                        o_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Motor.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString());
                        o_Motor.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Motor.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_FABRICANTE"]);
                        o_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MODELO"]);
                        o_Motor.TSN_HORA = 0;
                        o_Motor.TSN_MINUTO = 0;
                        o_Motor.TSN_CICLOS = 0;
                        o_Motor.TSO_HORA = 0;
                        o_Motor.TSO_MINUTO = 0;
                        o_Motor.TSO_CICLOS = 0;
                        l_Datos_Motor.Add(o_Motor);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GENM_DATOS_MOTOR_NO = l_Datos_Motor;

                    List<T_GEND_POSICION_MOTOR_PA> l_Posicion_Motor = new List<T_GEND_POSICION_MOTOR_PA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_POSICION_MOTOR_PA o_TGEND_POSICIONMOTORPA = new T_GEND_POSICION_MOTOR_PA();
                        o_TGEND_POSICIONMOTORPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONMOTORPA.XPOSICIONMOTORPA = CShrapEncryption.EncryptString(dr["ID_POSICION_MOTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONMOTORPA.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString().Trim());
                        o_TGEND_POSICIONMOTORPA.DESCRIPCION_POSICION = dr["DESCRIPCION"].ToString().Trim();
                        l_Posicion_Motor.Add(o_TGEND_POSICIONMOTORPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GEND_POSICION_MOTOR_PA = l_Posicion_Motor;

                    //Helice

                    List<T_GENM_DATOS_HELICE_NO> l_Datos_Helice = new List<T_GENM_DATOS_HELICE_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DATOS_HELICE_NO o_Genm_Helices_PA = new T_GENM_DATOS_HELICE_NO();
                        o_Genm_Helices_PA.XID_DATOS_HELICE_NO = "";
                        o_Genm_Helices_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helices_PA.ID_POSICION_HELICES_PA = Convert.ToInt32(dr["ID_POSICION_HELICES_PA"].ToString());
                        o_Genm_Helices_PA.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.DESC_FABRICANTE_HEL = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_FABRICANTE"]);
                        o_Genm_Helices_PA.DESC_MODELO_HEL = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MODELO"]);
                        o_Genm_Helices_PA.TSN_HORA = 0;
                        o_Genm_Helices_PA.TSN_MINUTO = 0;
                        o_Genm_Helices_PA.TSN_CICLOS = 0;
                        o_Genm_Helices_PA.TSO_HORA = 0;
                        o_Genm_Helices_PA.TSO_MINUTO = 0;
                        o_Genm_Helices_PA.TSO_CICLOS = 0;
                        l_Datos_Helice.Add(o_Genm_Helices_PA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GENM_DATOS_HELICE_NO = l_Datos_Helice;

                    List<T_GEND_POSICION_HELICES_PA> l_Posicion_Helice = new List<T_GEND_POSICION_HELICES_PA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GEND_POSICION_HELICES_PA o_TGEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICESPA.XPOSICIONHELICESPA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONHELICESPA.ID_POSICION_HELICES_PA = Convert.ToInt32(dr["ID_POSICION_HELICES_PA"].ToString().Trim());
                        l_Posicion_Helice.Add(o_TGEND_POSICIONHELICESPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GEND_POSICION_HELICES_PA = l_Posicion_Helice;

                    //Helicoptero

                    List<T_GENM_DATOS_HELICOPTERO_NO> l_Datos_Helicoptero = new List<T_GENM_DATOS_HELICOPTERO_NO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DATOS_HELICOPTERO_NO o_Genm_Helicoptero_PA = new T_GENM_DATOS_HELICOPTERO_NO();
                        o_Genm_Helicoptero_PA.XID_DATOS_HELICOPTERO_NO = "";
                        o_Genm_Helicoptero_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helicoptero_PA.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.ID_TIPO_HELICOPTERO_PA = Convert.ToInt32(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim());
                        o_Genm_Helicoptero_PA.DESC_FABRICANTE_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_FABRICANTE"]);
                        o_Genm_Helicoptero_PA.DESC_MODELO_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MODELO"]);
                        o_Genm_Helicoptero_PA.TSN_HORA = 0;
                        o_Genm_Helicoptero_PA.TSN_MINUTO = 0;
                        o_Genm_Helicoptero_PA.TSN_CICLOS = 0;
                        o_Genm_Helicoptero_PA.TSO_HORA = 0;
                        o_Genm_Helicoptero_PA.TSO_MINUTO = 0;
                        o_Genm_Helicoptero_PA.TSO_CICLOS = 0;
                        l_Datos_Helicoptero.Add(o_Genm_Helicoptero_PA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_GENM_DATOS_HELICOPTERO_NO = l_Datos_Helicoptero;

                    List<T_MAE_TIPO_HELICOPTERO_PA> l_Tipo_Helicoptero = new List<T_MAE_TIPO_HELICOPTERO_PA>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                        o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOHELICOPTEROPA.ID_TIPO_HELICOPTERO_PA = Convert.ToInt32(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim());
                        l_Tipo_Helicoptero.Add(o_TMAE_TIPOHELICOPTEROPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_MAE_TIPO_HELICOPTERO_PA = l_Tipo_Helicoptero;

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_MAE_AERODROMO = l_Aerodromo;
                    
                    

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;

                    List<T_MAE_SITUACION_IDS> l_MAE_SITUACION_IDS = new List<T_MAE_SITUACION_IDS>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_SITUACION_IDS o_MAE_SITUACION_IDS = new T_MAE_SITUACION_IDS();
                        o_MAE_SITUACION_IDS.ID_SITUACION_IDS = Convert.ToInt32(dr["ID_SITUACION_IDS"].ToString().Trim());
                        o_MAE_SITUACION_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_SITUACION_IDS.XID_SITUACION_IDS = CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_SITUACION_IDS.Add(o_MAE_SITUACION_IDS);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_SITUACION_IDS = l_MAE_SITUACION_IDS;

                    List<T_MAE_FASE_MANTENIMIENTO> l_Fase_Mantenimiento = new List<T_MAE_FASE_MANTENIMIENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_FASE_MANTENIMIENTO o_Fase_Vuelo = new T_MAE_FASE_MANTENIMIENTO();
                        o_Fase_Vuelo.ID_FASE_MANTENIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_MANTENIMIENTO"]);
                        o_Fase_Vuelo.XID_FASE_MANTENIMIENTO = CShrapEncryption.EncryptString(dr["ID_FASE_MANTENIMIENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Mantenimiento.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_MANTENIMIENTO = l_Fase_Mantenimiento;

                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_ids_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosHelice, XElement xEleDatosHelicoptero, XElement xEleDatosFalla, XElement xEleCorrectiva, XElement xEleComponente, XElement xEleCondicion, XElement xElePreventiva, XElement xEleRotorPrincipal, XElement xEleRotorCola, XElement xEleFaseSuceso, XElement xEleNaturaleza)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_ids_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suceso_NO", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_TITULO_SUCESO_NO);
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Localizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.LOCALIZACION_POSICION).ToUpper();
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;
                    cmd.Parameters.Add("In_Desc_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.DESC_TITULO);
                    
                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();
                    /*Datos Motor*/
                    cmd.Parameters.Add("In_Xml_Datos_Motor", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosMotor.ToString();
                    /*Datos Helice*/
                    cmd.Parameters.Add("In_Xml_Datos_Helice", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosHelice.ToString();
                    /*Datos Helicoptero*/
                    cmd.Parameters.Add("In_Xml_Datos_Helicoptero", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosHelicoptero.ToString();
                    /*Datos Falla*/
                    cmd.Parameters.Add("In_Xml_Datos_Falla", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosFalla.ToString();
                    /*Datos Correctiva*/
                    cmd.Parameters.Add("In_Xml_Correctiva", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleCorrectiva.ToString();
                    /*Datos Componente*/
                    cmd.Parameters.Add("In_Xml_Componente", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleComponente.ToString();
                    /*Datos Condicion*/
                    cmd.Parameters.Add("In_Xml_Condicion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleCondicion.ToString();
                    /*Datos Preventiva*/
                    cmd.Parameters.Add("In_Xml_Preventiva", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePreventiva.ToString();
                    /*Datos Fase Funcionamiento*/
                    cmd.Parameters.Add("In_Xml_RotorPrincipal", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRotorPrincipal.ToString();
                    /*Datos Rotor Principal*/
                    cmd.Parameters.Add("In_Xml_RotorCola", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRotorCola.ToString();
                    /*Datos Rotor Cola*/
                    cmd.Parameters.Add("In_Xml_FaseSuceso", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleFaseSuceso.ToString();
                    /*Datos Rotor Cola*/
                    cmd.Parameters.Add("In_Xml_Naturaleza", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleNaturaleza.ToString();
                  
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Suceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_update_ids_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosHelice, XElement xEleDatosHelicoptero, XElement xEleDatosFalla, XElement xEleCorrectiva, XElement xEleComponente, XElement xEleCondicion, XElement xElePreventiva, XElement xEleRotorPrincipal, XElement xEleRotorCola, XElement xEleFaseSuceso, XElement xEleNaturaleza)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_ids_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_TITULO_SUCESO_NO);
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Localizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.LOCALIZACION_POSICION).ToUpper();
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;
                    cmd.Parameters.Add("In_Desc_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.DESC_TITULO);
                    
                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();
                    /*Datos Motor*/
                    cmd.Parameters.Add("In_Xml_Datos_Motor", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosMotor.ToString();
                    /*Datos Helice*/
                    cmd.Parameters.Add("In_Xml_Datos_Helice", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosHelice.ToString();
                    /*Datos Helicoptero*/
                    cmd.Parameters.Add("In_Xml_Datos_Helicoptero", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosHelicoptero.ToString();
                    /*Datos Falla*/
                    cmd.Parameters.Add("In_Xml_Datos_Falla", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosFalla.ToString();
                    /*Datos Correctiva*/
                    cmd.Parameters.Add("In_Xml_Correctiva", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleCorrectiva.ToString();
                    /*Datos Componente*/
                    cmd.Parameters.Add("In_Xml_Componente", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleComponente.ToString();
                    /*Datos Condicion*/
                    cmd.Parameters.Add("In_Xml_Condicion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleCondicion.ToString();
                    /*Datos Preventiva*/
                    cmd.Parameters.Add("In_Xml_Preventiva", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePreventiva.ToString();
                    /*Datos Fase Funcionamiento*/
                    cmd.Parameters.Add("In_Xml_RotorPrincipal", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRotorPrincipal.ToString();
                    /*Datos Rotor Principal*/
                    cmd.Parameters.Add("In_Xml_RotorCola", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRotorCola.ToString();
                    /*Datos Rotor Cola*/
                    cmd.Parameters.Add("In_Xml_FaseSuceso", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleFaseSuceso.ToString();
                    /*Datos Naturaleza*/
                    cmd.Parameters.Add("In_Xml_Naturaleza", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleNaturaleza.ToString();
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
        public T_GENM_SUCESO_NO prd_get_datos_aero_no(string Id_Suceso, string Index, string Flg_Matricula, string Matricula)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_datos_aero_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Suceso, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(Index).Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flg_Matricula);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Matricula).ToUpper();
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motor_Aero_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pos_Motor_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Posicionhelicespa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipohelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Situacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mantenimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO = new T_GENM_DATOS_MOTOR_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO = new T_GENM_DATOS_HELICE_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO = new T_GENM_DATOS_HELICOPTERO_NO();
                    /**/
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO = new T_GENM_DATOS_ROT_PRIN_NO();
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_COLA_NO = new T_GENM_DATOS_ROT_COLA_NO();
                    /**/
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_PRINCIPAL_NO.l_T_GENM_DATOS_ROT_PRIN_NO = new List<T_GENM_DATOS_ROT_PRIN_NO>();
                    o_Suceso_NO.o_T_GENM_DATOS_ROTOR_COLA_NO.l_T_GENM_DATOS_ROT_COLA_NO = new List<T_GENM_DATOS_ROT_COLA_NO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_DATOS_BASICO_NO = DataUtil.ObjectToStringTryParse(dr["ID_DATOS_BASICO_NO"]).Equals(string.Empty) ? "" : (CShrapEncryption.EncryptString(dr["ID_DATOS_BASICO_NO"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["ID_FASE_VUELO"]).Equals(string.Empty) ? "" : (CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.XID_CAUSA_FALLO_IDS = DataUtil.ObjectToStringTryParse(dr["ID_CAUSA_FALLO_IDS"]).Equals(string.Empty) ? "" : (CShrapEncryption.EncryptString(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_PROCEDIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_PROCEDIMIENTO"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_HORA = DataUtil.ObjectToIntTryParse(dr["TSLMC_HORA"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_CICLO = DataUtil.ObjectToIntTryParse(dr["TSLMC_CICLO"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_CICLO = DataUtil.ObjectToIntTryParse(dr["TSN_CICLO"]);
                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSLMC_MINUTO"]);
                    }

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.T_MAE_AERODROMO = l_Aerodromo;

                    //Motor
                    
                    List<T_GENM_DATOS_MOTOR_NO> l_Datos_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_DATOS_MOTOR_NO o_Motor = new T_GENM_DATOS_MOTOR_NO();
                        o_Motor.XID_DATOS_MOTOR_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_MOTOR_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Motor.ID_POSICION_MOTOR_PA = DataUtil.ObjectToIntTryParse(dr["ID_POSICION_MOTOR_PA"]);
                        o_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Motor.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                        o_Motor.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                        o_Motor.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                        o_Motor.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                        o_Motor.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                        o_Motor.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                        l_Datos_Motor.Add(o_Motor);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GENM_DATOS_MOTOR_NO = l_Datos_Motor;

                    List<T_GEND_POSICION_MOTOR_PA> l_Posicion_Motor = new List<T_GEND_POSICION_MOTOR_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GEND_POSICION_MOTOR_PA o_TGEND_POSICIONMOTORPA = new T_GEND_POSICION_MOTOR_PA();
                        o_TGEND_POSICIONMOTORPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONMOTORPA.XPOSICIONMOTORPA = CShrapEncryption.EncryptString(dr["ID_POSICION_MOTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONMOTORPA.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString().Trim());
                        o_TGEND_POSICIONMOTORPA.DESCRIPCION_POSICION = dr["DESCRIPCION"].ToString().Trim();
                        l_Posicion_Motor.Add(o_TGEND_POSICIONMOTORPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.l_T_GEND_POSICION_MOTOR_PA = l_Posicion_Motor;

                    //Helice
                    
                    List<T_GENM_DATOS_HELICE_NO> l_Datos_Helice = new List<T_GENM_DATOS_HELICE_NO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_DATOS_HELICE_NO o_Helice = new T_GENM_DATOS_HELICE_NO();
                        o_Helice.XID_DATOS_HELICE_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_HELICE_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Helice.ID_POSICION_HELICES_PA = DataUtil.ObjectToIntTryParse(dr["ID_POSICION_HELICES_PA"]);
                        o_Helice.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Helice.DESC_FABRICANTE_HEL = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Helice.DESC_MODELO_HEL = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]); 
                        o_Helice.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                        o_Helice.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                        o_Helice.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                        o_Helice.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                        o_Helice.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                        o_Helice.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                        l_Datos_Helice.Add(o_Helice);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GENM_DATOS_HELICE_NO = l_Datos_Helice;

                    List<T_GEND_POSICION_HELICES_PA> l_Posicion_Helice = new List<T_GEND_POSICION_HELICES_PA>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GEND_POSICION_HELICES_PA o_TGEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICESPA.XPOSICIONHELICESPA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONHELICESPA.ID_POSICION_HELICES_PA = Convert.ToInt32(dr["ID_POSICION_HELICES_PA"].ToString().Trim());
                        l_Posicion_Helice.Add(o_TGEND_POSICIONHELICESPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.l_T_GEND_POSICION_HELICES_PA = l_Posicion_Helice;

                    //Helicoptero
                    
                    List<T_GENM_DATOS_HELICOPTERO_NO> l_Datos_Helicoptero = new List<T_GENM_DATOS_HELICOPTERO_NO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_DATOS_HELICOPTERO_NO o_Helicoptero = new T_GENM_DATOS_HELICOPTERO_NO();
                        o_Helicoptero.XID_DATOS_HELICOPTERO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_HELICOPTERO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Helicoptero.ID_TIPO_HELICOPTERO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_HELICOPTERO_PA"]);
                        o_Helicoptero.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Helicoptero.DESC_FABRICANTE_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Helicoptero.DESC_MODELO_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]); 
                        o_Helicoptero.TSN_HORA = DataUtil.ObjectToIntTryParse(dr["TSN_HORA"]);
                        o_Helicoptero.TSN_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSN_MINUTO"]);
                        o_Helicoptero.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSN_CICLOS"]);
                        o_Helicoptero.TSO_HORA = DataUtil.ObjectToIntTryParse(dr["TSO_HORA"]);
                        o_Helicoptero.TSO_MINUTO = DataUtil.ObjectToIntTryParse(dr["TSO_MINUTO"]);
                        o_Helicoptero.TSO_CICLOS = DataUtil.ObjectToIntTryParse(dr["TSO_CICLOS"]);
                        l_Datos_Helicoptero.Add(o_Helicoptero);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_GENM_DATOS_HELICOPTERO_NO = l_Datos_Helicoptero;

                    List<T_MAE_TIPO_HELICOPTERO_PA> l_Tipo_Helicoptero = new List<T_MAE_TIPO_HELICOPTERO_PA>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                        o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOHELICOPTEROPA.ID_TIPO_HELICOPTERO_PA = Convert.ToInt32(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim());
                        l_Tipo_Helicoptero.Add(o_TMAE_TIPOHELICOPTEROPA);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.l_T_MAE_TIPO_HELICOPTERO_PA = l_Tipo_Helicoptero;

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.XID_FASE_VUELO = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO = l_Fase_Vuelo;

                    List<T_MAE_SITUACION_IDS> l_MAE_SITUACION_IDS = new List<T_MAE_SITUACION_IDS>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_SITUACION_IDS o_MAE_SITUACION_IDS = new T_MAE_SITUACION_IDS();
                        o_MAE_SITUACION_IDS.ID_SITUACION_IDS = Convert.ToInt32(dr["ID_SITUACION_IDS"].ToString().Trim());
                        o_MAE_SITUACION_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_SITUACION_IDS.XID_SITUACION_IDS = CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_SITUACION_IDS.Add(o_MAE_SITUACION_IDS);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_SITUACION_IDS = l_MAE_SITUACION_IDS;

                    List<T_MAE_FASE_MANTENIMIENTO> l_Fase_Mantenimiento = new List<T_MAE_FASE_MANTENIMIENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_FASE_MANTENIMIENTO o_Fase_Vuelo = new T_MAE_FASE_MANTENIMIENTO();
                        o_Fase_Vuelo.ID_FASE_MANTENIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_MANTENIMIENTO"]);
                        o_Fase_Vuelo.XID_FASE_MANTENIMIENTO = CShrapEncryption.EncryptString(dr["ID_FASE_MANTENIMIENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Mantenimiento.Add(o_Fase_Vuelo);
                    }
                    o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_MANTENIMIENTO = l_Fase_Mantenimiento;


                    cn.Close();

                    return o_Suceso_NO;
                }
            }
        }
        public Dictionary<string, object> prd_baja_suceso_ids_no(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_baja_suceso_ids_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Suceso.FEC_ACT;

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
        public bool prd_valida_serie_motor(string Matricula, string Serie, int Id_Persona_Juridica, string Flg_Condicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_valida_serie_motor", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Matricula);
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Serie);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Flg_Condicion", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flg_Condicion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }
        public bool prd_valid_serie_helice(string Matricula, string Serie, int Id_Persona_Juridica, string Flg_Condicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_valid_serie_helice", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Matricula);
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Serie);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Flg_Condicion", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flg_Condicion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }
        public bool prd_valid_serie_helicop(string Matricula, string Serie, int Id_Persona_Juridica, string Flg_Condicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_valid_serie_helicop", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Matricula);
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Serie);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Flg_Condicion", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flg_Condicion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }
        public Dictionary<string, object> prd_insertar_masivo_ops(XElement xEleDatosSuceso, XElement xEleDatosBasico, XElement xEleDatosAmbientales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_insertar_masivo_ops", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Suceso", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos Suceso*/
                    cmd.Parameters.Add("In_Xml_Datos_Suceso", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosSuceso.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Ambientales*/
                    cmd.Parameters.Add("In_Xml_Datos_Ambientales", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosAmbientales.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("listaSuceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }

        }
        public bool prd_validando_titulo(string NOMBRE_TABLA, string NOMBRE_CAMPO, int VALOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_validando_titulo", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Tabla", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_TABLA.ToString().Trim();
                    cmd.Parameters.Add("In_Columna_Tabla", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_CAMPO.ToString().Trim();
                    cmd.Parameters.Add("In_Valor", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(VALOR);
                    cmd.Parameters.Add("Out_Cur_Tabla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }
        public Dictionary<string, object> prd_update_aga_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleDatosBasico, XElement xEleVehiculo, XElement xEleTitulo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_aga_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Ubicacion_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.ID_UBICACION_SUCESO);
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NUMERO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_FASE_VUELO);
                    cmd.Parameters.Add("In_Nombre_Explotador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.NOMBRE_EXPLOTADOR).ToUpper();
                    cmd.Parameters.Add("In_Flg_Notifica", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_NOTIFICA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Vehiculo*/
                    cmd.Parameters.Add("In_Xml_Vehiculo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleVehiculo.ToString();

                    /*Datos Titulo*/
                    cmd.Parameters.Add("In_Xml_Titulo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTitulo.ToString();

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

        public Dictionary<string, object> prd_baja_suceso_aga_no(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_baja_suceso_aga_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Suceso.FEC_ACT;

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
        public Dictionary<string, object> prd_update_nav_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAerodromo, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_nav_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TITULO_SUCESO_NO;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Obs_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_ADICIONAL);
                    cmd.Parameters.Add("In_Obs_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_TITULO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;
                    
                    /*Datos del Aerodromo*/
                    cmd.Parameters.Add("In_Xml_Aerodromo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAerodromo.ToString();

                    /*Datos del Notificador*/
                    cmd.Parameters.Add("In_Xml_Notificador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleNotificador.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("Id_Suceso", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }
        public Dictionary<string, object> prd_baja_suceso_nav_no(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_baja_suceso_nav_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Suceso.FEC_ACT;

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
        public Dictionary<string, object> prd_envio_suceso_no(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_envio_suceso_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Suceso.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Enviado", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.FLG_ENVIADO;
                    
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
        public List<T_GENM_SUCESO_NO> prd_pag_admin_suceso_no(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_pag_admin_suceso_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_NO> SucesoNO = new List<T_GENM_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();
                        o_SucesoNO.XID_SUCESO_NO = CShrapEncryption.EncryptString(dr["ID_SUCESO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        o_SucesoNO.NOMBRE_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_SucesoNO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_SucesoNO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_SucesoNO.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        o_SucesoNO.FECHA_ENVIADO = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO"]);
                        o_SucesoNO.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        SucesoNO.Add(o_SucesoNO);
                    }

                    cn.Close();
                    return SucesoNO;
                }
            }
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_aga(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_rpt_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vehiculo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Data = new T_GENM_SUCESO_NO();

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();
                        o_SucesoNO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        o_SucesoNO.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["DESC_TITULO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                        o_SucesoNO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dr["LOCALIZACION"]);
                        o_SucesoNO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_SucesoNO.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_SucesoNO.DESC_UBICACION_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_UBICACION_SUCESO"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);

                        o_SucesoNO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();
                        o_SucesoNO.o_T_GENM_DATOS_AERODROMO_NO.NOMBRE_EXPLOTADOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EXPLOTADOR"]);
                        o_SucesoNO.o_T_GENM_DATOS_AERODROMO_NO.DESC_AEROPUERTO = DataUtil.ObjectToStringTryParse(dr["DESC_AEROPUERTO"]);
                        l_Suceso.Add(o_SucesoNO);
                    }
                    o_Data.l_T_GENM_SUCESO_NO = l_Suceso;

                    

                    List<T_GENM_DATOS_BASICO_NO> l_Aeronave = new List<T_GENM_DATOS_BASICO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DATOS_BASICO_NO o_Aeronave = new T_GENM_DATOS_BASICO_NO();
                        o_Aeronave.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);

                        o_Aeronave.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Aeronave.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Aeronave.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Aeronave.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_ADMINISTRADOR"]);
                        o_Aeronave.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);

                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Data.l_T_GENM_DATOS_BASICO_NO = l_Aeronave;
                    

                    List<T_GENM_DATOS_VEHICULO_NO> l_Vehiculo = new List<T_GENM_DATOS_VEHICULO_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_DATOS_VEHICULO_NO o_Vehiculo = new T_GENM_DATOS_VEHICULO_NO();
                        o_Vehiculo.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);

                        o_Vehiculo.VEHICULO = DataUtil.ObjectToStringTryParse(dr["VEHICULO"]);
                        o_Vehiculo.PLACA_RODAJE = DataUtil.ObjectToStringTryParse(dr["PLACA_RODAJE"]);
                        o_Vehiculo.CODIGO_AD = DataUtil.ObjectToStringTryParse(dr["CODIGO_AD"]);
                        o_Vehiculo.PROPIETARIO = DataUtil.ObjectToStringTryParse(dr["PROPIETARIO"]);
                        o_Vehiculo.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Vehiculo.Add(o_Vehiculo);
                    }
                    o_Data.l_T_GENM_DATOS_VEHICULO_NO = l_Vehiculo;

                    if (tiporeporte)
                    {
                        o_Data.l_T_GENM_SUCESO_NO = o_Data.l_T_GENM_SUCESO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_BASICO_NO = o_Data.l_T_GENM_DATOS_BASICO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_VEHICULO_NO = o_Data.l_T_GENM_DATOS_VEHICULO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                    }

                    cn.Close();
                    return o_Data;
                }
            }
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_nav(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_rpt_suceso_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Titulo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Air_Pilot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Adicional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Data = new T_GENM_SUCESO_NO();

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();
                        o_SucesoNO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        //o_SucesoNO.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["DESC_TITULO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                        o_SucesoNO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);

                        o_SucesoNO.o_T_GENM_DATOS_AERODROMO_NO = new T_GENM_DATOS_AERODROMO_NO();
                        o_SucesoNO.o_T_GENM_DATOS_AERODROMO_NO.CODIGO_DEPENDENCIA = DataUtil.ObjectToStringTryParse(dr["CODIGO_DEPENDENCIA"]);
                        l_Suceso.Add(o_SucesoNO);
                    }
                    o_Data.l_T_GENM_SUCESO_NO = l_Suceso;

                    

                    List<T_MAE_TITULO_SUCESO_NO> l_Titulo = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Titulo = new T_MAE_TITULO_SUCESO_NO();
                        o_Titulo.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Titulo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Titulo.OBS_TITULO = DataUtil.ObjectToStringTryParse(dr["OBS_TITULO"]);
                        o_Titulo.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Titulo.Add(o_Titulo);
                    }
                    o_Data.l_T_MAE_TITULO_SUCESO_NO = l_Titulo;
                    

                    List<T_GENM_DATOS_BASICO_NAV_NO> l_Aeronave = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_DATOS_BASICO_NAV_NO o_Aeronave = new T_GENM_DATOS_BASICO_NAV_NO();
                        o_Aeronave.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);

                        o_Aeronave.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Aeronave.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Aeronave.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Aeronave.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_ADMINISTRADOR"]);
                        o_Aeronave.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_Aeronave.DESC_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_Aeronave.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Aeronave.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(dr["NRO_PASAJERO"]);

                        o_Aeronave.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_Aeronave.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Aeronave.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Aeronave.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Data.l_T_GENM_DATOS_BASICO_NAV_NO = l_Aeronave;
                    

                    List<T_GENM_NOTIFICADOR_NO> l_Notificador = new List<T_GENM_NOTIFICADOR_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_NOTIFICADOR_NO o_Notificador = new T_GENM_NOTIFICADOR_NO();
                        o_Notificador.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Notificador.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                        o_Notificador.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                        o_Notificador.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Notificador.Add(o_Notificador);
                    }
                    o_Data.l_T_GENM_NOTIFICADOR_NO = l_Notificador;

                    if (tiporeporte)
                    {
                        o_Data.l_T_GENM_SUCESO_NO = o_Data.l_T_GENM_SUCESO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_MAE_TITULO_SUCESO_NO = o_Data.l_T_MAE_TITULO_SUCESO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_BASICO_NAV_NO = o_Data.l_T_GENM_DATOS_BASICO_NAV_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_NOTIFICADOR_NO = o_Data.l_T_GENM_NOTIFICADOR_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                    }
                    cn.Close();
                    return o_Data;
                }
            }
        }
        public T_GENM_SUCESO_NO prd_rpt_suceso_ids(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_rpt_suceso_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Correctiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Componente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Defecto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Preventiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Data = new T_GENM_SUCESO_NO();

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();
                        o_SucesoNO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        o_SucesoNO.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["OBS_TITULO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                        o_SucesoNO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_SucesoNO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                        o_SucesoNO.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Suceso.Add(o_SucesoNO);
                    }
                    o_Data.l_T_GENM_SUCESO_NO = l_Suceso;

                    

                    List<T_GENM_DATOS_BASICO_NO> l_Aeronave = new List<T_GENM_DATOS_BASICO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DATOS_BASICO_NO o_Aeronave = new T_GENM_DATOS_BASICO_NO();
                        o_Aeronave.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Aeronave.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Aeronave.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Aeronave.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Aeronave.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Aeronave.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_Aeronave.DESC_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_Aeronave.DESC_FASE_MANTENIMIENTO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_MANTENIMIENTO"]);
                        o_Aeronave.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_Aeronave.DESC_PROCEDIMIENTO = DataUtil.ObjectToStringTryParse(dr["DESC_PROCEDIMIENTO"]);
                        o_Aeronave.DESC_CAUSA_FALLO = DataUtil.ObjectToStringTryParse(dr["DESC_CAUSA"]);
                        o_Aeronave.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Aeronave.HORA_TSN_CICLO = DataUtil.ObjectToStringTryParse(dr["TSN_CICLO"]);
                        o_Aeronave.HORA_TSLMC_HORA = DataUtil.ObjectToStringTryParse(dr["TSLMC_HORA"]);
                        o_Aeronave.HORA_TSLMC_CICLO = DataUtil.ObjectToStringTryParse(dr["TSLMC_CICLO"]);
                        o_Aeronave.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Data.l_T_GENM_DATOS_BASICO_NO = l_Aeronave;
                    

                    List<T_GENM_DATOS_MOTOR_NO> l_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_DATOS_MOTOR_NO o_Motor = new T_GENM_DATOS_MOTOR_NO();
                        o_Motor.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Motor.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Motor.DESC_POSICION = DataUtil.ObjectToStringTryParse(dr["DES_POSICION"]);
                        o_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Motor.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Motor.HORA_TSN_CICLO = DataUtil.ObjectToStringTryParse(dr["TSN_CICLOS"]);
                        o_Motor.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dr["TSO_HORA"]);
                        o_Motor.HORA_TSO_CICLO = DataUtil.ObjectToStringTryParse(dr["TSO_CICLOS"]);
                        o_Motor.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Motor.Add(o_Motor);
                    }
                    o_Data.l_T_GENM_DATOS_MOTOR_NO = l_Motor;
                    

                    List<T_GENM_DATOS_HELICE_NO> l_Helice = new List<T_GENM_DATOS_HELICE_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DATOS_HELICE_NO o_Helice = new T_GENM_DATOS_HELICE_NO();
                        o_Helice.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Helice.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Helice.DESC_POSICION = DataUtil.ObjectToStringTryParse(dr["DES_POSICION"]);
                        o_Helice.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Helice.DESC_FABRICANTE_HEL = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Helice.DESC_MODELO_HEL = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Helice.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Helice.HORA_TSN_CICLO = DataUtil.ObjectToStringTryParse(dr["TSN_CICLOS"]);
                        o_Helice.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dr["TSO_HORA"]);
                        o_Helice.HORA_TSO_CICLO = DataUtil.ObjectToStringTryParse(dr["TSO_CICLOS"]);
                        o_Helice.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Helice.Add(o_Helice);
                    }
                    o_Data.l_T_GENM_DATOS_HELICE_NO = l_Helice;
                    

                    List<T_GENM_DATOS_HELICOPTERO_NO> l_Helicoptero = new List<T_GENM_DATOS_HELICOPTERO_NO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_DATOS_HELICOPTERO_NO o_Helicoptero = new T_GENM_DATOS_HELICOPTERO_NO();
                        o_Helicoptero.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Helicoptero.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Helicoptero.DESC_POSICION = DataUtil.ObjectToStringTryParse(dr["DES_POSICION"]);
                        o_Helicoptero.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Helicoptero.DESC_FABRICANTE_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Helicoptero.DESC_MODELO_HELICOP = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Helicoptero.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Helicoptero.HORA_TSN_CICLO = DataUtil.ObjectToStringTryParse(dr["TSN_CICLOS"]);
                        o_Helicoptero.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dr["TSO_HORA"]);
                        o_Helicoptero.HORA_TSO_CICLO = DataUtil.ObjectToStringTryParse(dr["TSO_CICLOS"]);
                        o_Helicoptero.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Helicoptero.Add(o_Helicoptero);
                    }
                    o_Data.l_T_GENM_DATOS_HELICOPTERO_NO = l_Helicoptero;
                    

                    List<T_GENM_COMPONENTE_FALLA_NO> l_Falla = new List<T_GENM_COMPONENTE_FALLA_NO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_COMPONENTE_FALLA_NO o_Falla = new T_GENM_COMPONENTE_FALLA_NO();
                        o_Falla.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Falla.CODIGO_ATA = DataUtil.ObjectToStringTryParse(dr["DESC_CODIGO_ATA"]);
                        o_Falla.SISTEMA = DataUtil.ObjectToStringTryParse(dr["SISTEMA"]);
                        o_Falla.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        o_Falla.FABRICANTE = DataUtil.ObjectToStringTryParse(dr["FABRICANTE"]);
                        o_Falla.MODELO = DataUtil.ObjectToStringTryParse(dr["MODELO"]);
                        o_Falla.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Falla.NUMERO_PARTE = DataUtil.ObjectToStringTryParse(dr["NUMERO_PARTE"]);
                        o_Falla.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Falla.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dr["TSO_HORA"]);
                        o_Falla.DESC_PARTE = DataUtil.ObjectToStringTryParse(dr["DESC_PARTE"]);
                        o_Falla.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Falla.Add(o_Falla);
                    }
                    o_Data.l_T_GENM_COMPONENTE_FALLA_NO = l_Falla;
                    

                    List<T_GENM_ACCION_CORRECTIVA_NO> l_Correctiva = new List<T_GENM_ACCION_CORRECTIVA_NO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_ACCION_CORRECTIVA_NO o_Correctiva = new T_GENM_ACCION_CORRECTIVA_NO();
                        o_Correctiva.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Correctiva.DESC_CARGO = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO"]);
                        o_Correctiva.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Correctiva.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Correctiva.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Correctiva.CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["CERTIFICADO"]);
                        o_Correctiva.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        o_Correctiva.DOCUMENTO_REFERENCIA = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_REFERENCIA"]);
                        o_Correctiva.OBS_CORRECTIVA = DataUtil.ObjectToStringTryParse(dr["OBS_CORRECTIVA"]);
                        o_Correctiva.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Correctiva.Add(o_Correctiva);
                    }
                    o_Data.l_T_GENM_ACCION_CORRECTIVA_NO = l_Correctiva;
                    

                    List<T_GEND_COMPO_CORRECTIVA_NO> l_Componente = new List<T_GEND_COMPO_CORRECTIVA_NO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GEND_COMPO_CORRECTIVA_NO o_Componente = new T_GEND_COMPO_CORRECTIVA_NO();
                        o_Componente.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Componente.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        o_Componente.FABRICANTE = DataUtil.ObjectToStringTryParse(dr["FABRICANTE"]);
                        o_Componente.MODELO = DataUtil.ObjectToStringTryParse(dr["MODELO"]);
                        o_Componente.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Componente.NUMERO_PARTE = DataUtil.ObjectToStringTryParse(dr["NUMERO_PARTE"]);
                        o_Componente.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Componente.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dr["TSO_HORA"]);
                        o_Componente.DESC_PARTE = DataUtil.ObjectToStringTryParse(dr["DESC_PARTE"]);
                        o_Componente.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Componente.Add(o_Componente);
                    }
                    o_Data.l_T_GEND_COMPO_CORRECTIVA_NO = l_Componente;
                    

                    List<T_GEND_CONDICION_AERONAVE_NO> l_Condicion = new List<T_GEND_CONDICION_AERONAVE_NO>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GEND_CONDICION_AERONAVE_NO o_Condicion = new T_GEND_CONDICION_AERONAVE_NO();
                        o_Condicion.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Condicion.COND_AERONAVE = DataUtil.ObjectToStringTryParse(dr["COND_AERONAVE"]);
                        o_Condicion.EXP_SUCESO = DataUtil.ObjectToStringTryParse(dr["EXP_SUCESO"]);
                        o_Condicion.SUCESO_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["SUCESO_FABRICANTE"]);
                        o_Condicion.COMPONENTE_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["COMPONENTE_FABRICANTE"]);
                        o_Condicion.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Condicion.Add(o_Condicion);
                    }
                    o_Data.l_T_GEND_CONDICION_AERONAVE_NO = l_Condicion;
                    

                    List<T_GENM_ACCION_PREVENTIVA_NO> l_Preventiva = new List<T_GENM_ACCION_PREVENTIVA_NO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_ACCION_PREVENTIVA_NO o_Preventiva = new T_GENM_ACCION_PREVENTIVA_NO();
                        o_Preventiva.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Preventiva.DESC_CARGO = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO"]);
                        o_Preventiva.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Preventiva.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Preventiva.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Preventiva.CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["CERTIFICADO"]);
                        o_Preventiva.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        o_Preventiva.OBS_PREVENTIVA = DataUtil.ObjectToStringTryParse(dr["OBS_PREVENTIVA"]);
                        o_Preventiva.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Preventiva.Add(o_Preventiva);
                    }
                    o_Data.l_T_GENM_ACCION_PREVENTIVA_NO = l_Preventiva;

                    if (tiporeporte)
                    {
                        o_Data.l_T_GENM_SUCESO_NO = o_Data.l_T_GENM_SUCESO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_BASICO_NO = o_Data.l_T_GENM_DATOS_BASICO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_MOTOR_NO = o_Data.l_T_GENM_DATOS_MOTOR_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_HELICE_NO = o_Data.l_T_GENM_DATOS_HELICE_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_HELICOPTERO_NO = o_Data.l_T_GENM_DATOS_HELICOPTERO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_COMPONENTE_FALLA_NO = o_Data.l_T_GENM_COMPONENTE_FALLA_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_ACCION_CORRECTIVA_NO = o_Data.l_T_GENM_ACCION_CORRECTIVA_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GEND_COMPO_CORRECTIVA_NO = o_Data.l_T_GEND_COMPO_CORRECTIVA_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GEND_CONDICION_AERONAVE_NO = o_Data.l_T_GEND_CONDICION_AERONAVE_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_ACCION_PREVENTIVA_NO = o_Data.l_T_GENM_ACCION_PREVENTIVA_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                    }
                    
                    cn.Close();
                    return o_Data;
                }
            }
        }

        public T_GENM_SUCESO_NO prd_rpt_suceso_ibis(int Id_Persona_Juridica, int Id_Tipo_Suceso, string str_fec_ini, string str_fec_fin, bool tiporeporte)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_rpt_suceso_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aves_NO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Afectacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ambiental", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_SUCESO_NO o_Data = new T_GENM_SUCESO_NO();

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_SucesoNO = new T_GENM_SUCESO_NO();
                        o_SucesoNO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_SucesoNO.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                        o_SucesoNO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_SucesoNO.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_SucesoNO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                        o_SucesoNO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_SucesoNO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_SucesoNO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                        o_SucesoNO.DESC_NATURALEZA_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_NATURALEZA_VUELO"]);
                        o_SucesoNO.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                        o_SucesoNO.LUGAR = DataUtil.ObjectToStringTryParse(dr["LUGAR"]);
                        o_SucesoNO.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Suceso.Add(o_SucesoNO);
                    }
                    o_Data.l_T_GENM_SUCESO_NO = l_Suceso;
                                        
                    List<T_GENM_DATOS_AVES_NO> l_Aves = new List<T_GENM_DATOS_AVES_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DATOS_AVES_NO o_Aves = new T_GENM_DATOS_AVES_NO();
                        o_Aves.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Aves.NOMBRE_ESPECIE = DataUtil.ObjectToStringTryParse(dr["DESC_ESPECIE_AVE"]);
                        o_Aves.DESC_TAMANO = DataUtil.ObjectToStringTryParse(dr["DESC_TAMANO"]);
                        o_Aves.DESC_AVE_OBSERVADA = DataUtil.ObjectToStringTryParse(dr["DESC_AVE_OBSERVADA"]);
                        o_Aves.DESC_AVE_GOLPEADA = DataUtil.ObjectToStringTryParse(dr["DESC_AVE_GOLPEADA"]);
                        o_Aves.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Aves.Add(o_Aves);
                    }
                    o_Data.l_T_GENM_DATOS_AVES_NO = l_Aves;
                    
                    
                    List<T_GENM_DATOS_BASICO_NO> l_Aeronave = new List<T_GENM_DATOS_BASICO_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_DATOS_BASICO_NO o_Aeronave = new T_GENM_DATOS_BASICO_NO();
                        o_Aeronave.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Aeronave.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Aeronave.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Aeronave.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Aeronave.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Aeronave.DESC_AERODROMO_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_Aeronave.DESC_AERODROMO_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_Aeronave.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_Aeronave.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(dr["NIVEL_VUELO_ALTITUD"]);
                        o_Aeronave.PISTA_UTILIZADA = DataUtil.ObjectToStringTryParse(dr["PISTA_UTILIZADA"]);
                        o_Aeronave.RUMBO = DataUtil.ObjectToStringTryParse(dr["RUMBO"]);
                        o_Aeronave.IAS = DataUtil.ObjectToStringTryParse(dr["IAS"]);
                        o_Aeronave.DESC_NATURALEZA_VUELO = o_Data.l_T_GENM_SUCESO_NO.Where(p => p.NUMERO_GENERADO == o_Aeronave.COD_SUCESO).FirstOrDefault().DESC_NATURALEZA_VUELO;
                        o_Aeronave.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(dr["NRO_PASAJERO"]);
                        o_Aeronave.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        o_Aeronave.NRO_TRIPULANTE = DataUtil.ObjectToIntTryParse(dr["NRO_TRIPULANTE"]);
                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Data.l_T_GENM_DATOS_BASICO_NO = l_Aeronave;
                                       

                    List<T_GENM_DATOS_MOTOR_NO> l_Motor = new List<T_GENM_DATOS_MOTOR_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DATOS_MOTOR_NO o_Motor = new T_GENM_DATOS_MOTOR_NO();
                        o_Motor.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Motor.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Motor.DESC_POSICION = DataUtil.ObjectToStringTryParse(dr["DES_POSICION"]);
                        o_Motor.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        o_Motor.DESC_FABRICANTE_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Motor.DESC_MODELO_MOT = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Motor.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dr["TSN_HORA"]);
                        o_Motor.HORA_TSN_CICLO = DataUtil.ObjectToStringTryParse(dr["TSN_CICLOS"]);
                        o_Motor.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dr["TSO_HORA"]);
                        o_Motor.HORA_TSO_CICLO = DataUtil.ObjectToStringTryParse(dr["TSO_CICLOS"]);
                        o_Motor.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Motor.Add(o_Motor);
                    }
                    o_Data.l_T_GENM_DATOS_MOTOR_NO = l_Motor;
                    

                    List<T_GENM_AFECTACION> l_Afectacion = new List<T_GENM_AFECTACION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_AFECTACION o_Afectacion = new T_GENM_AFECTACION();
                        o_Afectacion.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Afectacion.DESC_PARTE_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Afectacion.DESC_TRIPULACION = DataUtil.ObjectToStringTryParse(dr["DESC_TRIPULACION"]);
                        o_Afectacion.DESC_CONSENCUENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_CONSECUENCIA"]);
                        o_Afectacion.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Afectacion.Add(o_Afectacion);
                    }
                    o_Data.l_T_GENM_AFECTACION = l_Afectacion;
                    

                    List<T_GENM_DATOS_AMBIENTALES_NO> l_Ambiental = new List<T_GENM_DATOS_AMBIENTALES_NO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DATOS_AMBIENTALES_NO o_Ambiental = new T_GENM_DATOS_AMBIENTALES_NO();
                        o_Ambiental.COD_SUCESO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Ambiental.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(dr["DIRECCION_AMB"]);
                        o_Ambiental.VELOCIDAD_AMB = DataUtil.ObjectToDecimalTryParse(dr["VELOCIDAD_AMB"]);
                        o_Ambiental.DESC_TIPO_NUBE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_NUBE"]);
                        o_Ambiental.ALTITUD_AMB = DataUtil.ObjectToDecimalTryParse(dr["ALTITUD_AMB"]);
                        o_Ambiental.DESC_TIPO_PREIPITACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PREIPITACION"]);
                        o_Ambiental.DESC_TIPO_INTENSIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INTENSIDAD"]);
                        o_Ambiental.DESC_ESTADO_PISTA = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_PISTA"]);
                        o_Ambiental.DESC_TIPO_CATEGORIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CATEGORIA"]);
                        o_Ambiental.VISIBILIDAD = DataUtil.ObjectToIntTryParse(dr["VISIBILIDAD"]);
                        o_Ambiental.DESC_TIPO_VISIBILIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_VISIBILIDAD"]);
                        o_Ambiental.DESC_TIPO_NIEBLA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_NIEBLA"]);
                        o_Ambiental.DESC_TIPO_HELADA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_HELADA"]);
                        o_Ambiental.DESC_TIPO_TURBULENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_TURBULENCIA"]);
                        o_Ambiental.TEMPERATURA = DataUtil.ObjectToDecimalTryParse(dr["TEMPERATURA"]);
                        o_Ambiental.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(dr["FLG_ENVIADO"]);
                        l_Ambiental.Add(o_Ambiental);
                    }
                    o_Data.l_T_GENM_DATOS_AMBIENTALES_NO = l_Ambiental;
                    

                    if (tiporeporte)
                    {
                        o_Data.l_T_GENM_SUCESO_NO = o_Data.l_T_GENM_SUCESO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_AVES_NO = o_Data.l_T_GENM_DATOS_AVES_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_BASICO_NO = o_Data.l_T_GENM_DATOS_BASICO_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_MOTOR_NO = o_Data.l_T_GENM_DATOS_MOTOR_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_AFECTACION = o_Data.l_T_GENM_AFECTACION.Where(p => p.FLG_ENVIADO == 1).ToList();
                        o_Data.l_T_GENM_DATOS_AMBIENTALES_NO = o_Data.l_T_GENM_DATOS_AMBIENTALES_NO.Where(p => p.FLG_ENVIADO == 1).ToList();
                    }
                    cn.Close();
                    return o_Data;
                }
            }
        }


        public Dictionary<string, object> prd_update_ibis_no(T_GENM_SUCESO_NO o_SUCESO_NO, XElement xEleAves, XElement xEleAfectacion, XElement xEleParteAeronave, XElement xEleConsecuencia, XElement xEleDatosBasico, XElement xEleDatosMotor, XElement xEleDatosAmbientales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_update_ibis_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_SUCESO_NO.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.HORA_SUCESO);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_HABILITACION);
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_SUCESO);
                    cmd.Parameters.Add("In_Obs_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_SUCESO_NO.OBS_ADICIONAL);
                    cmd.Parameters.Add("In_Id_Naturaleza_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_SUCESO_NO.ID_NATURALEZA_VUELO);
                    cmd.Parameters.Add("In_Flg_Determinado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_DETERMINADO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_SUCESO_NO.FEC_REG;

                    /*Datos Aves*/
                    cmd.Parameters.Add("In_Xml_Aves", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAves.ToString();

                    /*Datos Afectacion*/
                    cmd.Parameters.Add("In_Xml_Afectacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAfectacion.ToString();

                    cmd.Parameters.Add("In_Xml_Parte_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleParteAeronave.ToString();

                    cmd.Parameters.Add("In_Xml_Consecuencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleConsecuencia.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Datos_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Motor*/
                    cmd.Parameters.Add("In_Xml_Datos_Motor", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosMotor.ToString();


                    /*Datos Ambientales*/
                    cmd.Parameters.Add("In_Xml_Datos_Ambientales", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosAmbientales.ToString();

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
        public Dictionary<string, object> prd_baja_suceso_ibis(T_GENM_SUCESO_NO o_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_baja_suceso_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Suceso.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Suceso.FEC_ACT;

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

        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_lider(int In_Id_Tipo_Suceso, int In_Flg_Enviado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_listar_empresa_lider", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Tipo_Suceso;
                    cmd.Parameters.Add("In_Flg_Enviado", OracleDbType.Int32, ParameterDirection.Input).Value = In_Flg_Enviado;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }

        public T_GENM_SUCESO_NO prd_get_suceso_ibis_aga(string Id_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_suceso_ibis_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Enviado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Situacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Notificacion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Suceso.FLG_ENVIADO = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());
                    o_Suceso.FLG_SITUACION_TRAMITE = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString().Trim());


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Suceso.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Suceso.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Suceso.XFECHA_SUCESO = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_Suceso.LUGAR = DataUtil.ObjectToStringTryParse(dr["LUGAR"]);
                        o_Suceso.DESC_TIPO_SUCESO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SUCESO"]);
                    }

                    cn.Close();
                    return o_Suceso;
                }
            }
        }

        public List<T_GENM_SUCESO_NO> prd_get_codigo_suceso(int Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_codigo_suceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Suceso;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Anio;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_Suceso.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Suceso.CORREO_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(dr["CORREO_NOTIFICADOR_NO"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    cn.Close();
                    return l_Suceso;
                }
            }
        }

        public List<T_GENM_SUCESO_NO> prd_get_codigo_suceso_aga(int Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Anio, int Id_Titulo_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_codigo_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Tipo_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Suceso;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Anio;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Titulo_Suceso;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_Suceso.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Suceso.CORREO_NOTIFICADOR_NO = DataUtil.ObjectToStringTryParse(dr["CORREO_NOTIFICADOR_NO"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    cn.Close();
                    return l_Suceso;
                }
            }
        }

        public List<T_MAE_ANO> prd_listar_ano_suceso(int Id_Persona_Juridica, int Id_Tipo_Suceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_listar_ano_suceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Suceso;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_MAE_ANO = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
                        o_TMAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_TMAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ANO.Add(o_TMAE_ANO);
                    }

                    cn.Close();
                    return l_MAE_ANO;

                }
            }
        }

        public Dictionary<string, object> prd_bandeja_correo_no(T_GENM_SUCESO_NO objSuceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_bandeja_correo_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero_Gen", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Codigo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Suceso_No", OracleDbType.Int32, ParameterDirection.Input).Value = objSuceso.ID_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = objSuceso.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objSuceso.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objSuceso.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("CodigoNotificacion", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("CodigoSuceso", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("CorreoUsuario", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_rai()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_listar_empresa_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }

        public List<T_MAE_ANO> prd_get_anio_rai(int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_anio_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_MAE_ANO = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
                        o_TMAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_TMAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ANO.Add(o_TMAE_ANO);
                    }

                    cn.Close();
                    return l_MAE_ANO;

                }
            }
        }

        public List<T_GENM_SUCESO_NO> prd_get_codigo_rai(int Id_Persona_Juridica, int Id_Ano, string Id_Taxanomia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_codigo_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Taxanomia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Taxanomia;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_RAI"]);
                        o_Suceso.NOMBRE_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    cn.Close();
                    return l_Suceso;
                }
            }
        }

    }
}
