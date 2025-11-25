using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_EVALUACION_COMPLEMENTARIA_DA : BaseConexion
    {
        public T_GENM_EVALUACION_COMPLEMENTARIA prd_get_datos_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_datos_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Evaluacion.XID_EVALUACION_COMPLEMENTARIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Evaluacion", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Programacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Chequeo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dimension", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Air", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion_Complementaria = new T_GENM_EVALUACION_COMPLEMENTARIA();

                    o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION = new T_GENM_AERONAVE_EVALUACION();
                    o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_RESULTADO = new T_GEND_EVALUACION_RESULTADO();
                    o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_ARCHIVO = new T_GEND_EVALUACION_ARCHIVO();
                    o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_ARCHIVO.l_T_GEND_EVALUACION_ARCHIVO = new List<T_GEND_EVALUACION_ARCHIVO>();
                    o_Evaluacion_Complementaria.o_T_GENM_EVALUADOR_LICENCIA = new T_GENM_EVALUADOR_LICENCIA();

                    o_Evaluacion_Complementaria.FLG_EVALUACION = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Evaluacion_Complementaria.FLG_SATISFACTORIA = "1";
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_IDE o_Programacion = new T_GENM_PROGRAMACION_IDE();
                        o_Programacion.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_PROGRAMACION_IDE"]);
                        o_Programacion.XID_PROGRAMACION_IDE = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_IDE"].ToString(), VariablesWeb.AuthKey);
                        o_Programacion.DESC_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Programacion.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_Programacion.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_Programacion.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_Programacion.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_Programacion.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Programacion.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Programacion.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Programacion.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_Programacion.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Programacion.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_Programacion.DIA_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["DIA_PROGRAMACION"]);
                        o_Evaluacion_Complementaria.o_T_GENM_PROGRAMACION_IDE = o_Programacion;
                    }

                    List<T_MAE_TIPO_CHEQUEO> l_MAE_TIPO_CHEQUEO = new List<T_MAE_TIPO_CHEQUEO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_CHEQUEO o_Tipo_Chequeo = new T_MAE_TIPO_CHEQUEO();
                        o_Tipo_Chequeo.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                        o_Tipo_Chequeo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_TIPO_CHEQUEO.Add(o_Tipo_Chequeo);
                    }
                    o_Evaluacion_Complementaria.l_T_MAE_TIPO_CHEQUEO = l_MAE_TIPO_CHEQUEO;

                    List<T_MAE_TIPO_EVALUACION> l_MAE_TIPO_EVALUACION = new List<T_MAE_TIPO_EVALUACION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_EVALUACION o_Tipo_Evaluacion = new T_MAE_TIPO_EVALUACION();
                        o_Tipo_Evaluacion.ID_TIPO_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_EVALUACION"]);
                        o_Tipo_Evaluacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_TIPO_EVALUACION.Add(o_Tipo_Evaluacion);
                    }
                    o_Evaluacion_Complementaria.l_T_MAE_TIPO_EVALUACION = l_MAE_TIPO_EVALUACION;

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Evaluacion_Complementaria.l_T_MAE_AERODROMO = l_MAE_AERODROMO;

                    //Datos de la Aeronave
                    List<T_GENM_AERONAVE_PA> l_Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        l_Aeronave.Add(o_Aeronave);
                    }
                    o_Evaluacion_Complementaria.l_T_GENM_AERONAVE_PA = l_Aeronave;

                    //Datos del Tipo de Licencia
                    List<T_MAE_TIPO_LICENCIA> l_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Evaluacion_Complementaria.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;

                    //Datos de la Lista
                    //List<T_MAE_DIMENSION_IDE> l_Dimension_IDE = new List<T_MAE_DIMENSION_IDE>();
                    //foreach (DataRow dr in ds.Tables[6].Rows)
                    //{
                    //    T_MAE_DIMENSION_IDE o_Dimension_IDE = new T_MAE_DIMENSION_IDE();
                    //    o_Dimension_IDE.ID_DIMENSION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_DIMENSION_IDE"]);
                    //    o_Dimension_IDE.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                    //    l_Dimension_IDE.Add(o_Dimension_IDE);
                    //}
                    //o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_RESULTADO.l_T_MAE_DIMENSION_IDE = l_Dimension_IDE;
                    List<T_GENM_CONTENIDO_LISTA_DSA> l_Contenido_Dimension = new List<T_GENM_CONTENIDO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_DSA o_Contenido_Dimension_IDE = new T_GENM_CONTENIDO_LISTA_DSA();
                        o_Contenido_Dimension_IDE.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Contenido_Dimension_IDE.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty); //DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Contenido_Dimension.Add(o_Contenido_Dimension_IDE);
                    }
                    o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_RESULTADO.l_T_GENM_CONTENIDO_DIMENSION = l_Contenido_Dimension;

                    //Datos de la Lista
                    List<T_MAE_RESULTADO_LISTA_DSA> l_Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_RESULTADO_LISTA_DSA o_Resultado = new T_MAE_RESULTADO_LISTA_DSA();
                        o_Resultado.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Resultado.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Resultado.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Resultado.Add(o_Resultado);
                    }
                    o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_RESULTADO.l_T_MAE_RESULTADO_LISTA_DSA = l_Resultado;

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_EVALUADOR_LICENCIA o_Evaluador = new T_GENM_EVALUADOR_LICENCIA();                        
                        o_Evaluador.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(dr["NOMBRES_EVAL"]);
                        o_Evaluador.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_EVAL"]);
                        o_Evaluador.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_EVAL"]);
                        o_Evaluador.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Evaluador.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_FUNCION"]);                        
                        o_Evaluador.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Evaluador.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Evaluador.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Evaluador.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Evaluacion_Complementaria.o_T_GENM_EVALUADOR_LICENCIA = o_Evaluador;
                    }

                    if (o_Evaluacion_Complementaria.FLG_EVALUACION)
                    {

                        foreach (DataRow dr in ds.Tables[8].Rows)
                        {

                            o_Evaluacion_Complementaria.XID_EVALUACION_COMPLEMENTARIA = CShrapEncryption.EncryptString(dr["ID_EVALUACION_COMPLEMENTARIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            //o_Evaluacion_Complementaria.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Evaluacion_Complementaria.ID_TIPO_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_EVALUACION"]);
                            o_Evaluacion_Complementaria.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CHEQUEO"]);
                            o_Evaluacion_Complementaria.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                            o_Evaluacion_Complementaria.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                            o_Evaluacion_Complementaria.OBSERVACION_EVALUACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_EVALUACION"]);
                            o_Evaluacion_Complementaria.FLG_SATISFACTORIA = DataUtil.ObjectToStringTryParse(dr["FLG_SATISFACTORIA"]);
                            o_Evaluacion_Complementaria.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Evaluacion_Complementaria.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Evaluacion_Complementaria.FLG_ACCESO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACCESO"].ToString().Trim()));

                        }

                        foreach (DataRow dr in ds.Tables[9].Rows)
                        {                            
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XID_AERONAVE_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AERONAVE_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XID_EVALUACION_COMPLEMENTARIA = CShrapEncryption.EncryptString(dr["ID_EVALUACION_COMPLEMENTARIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);                            
                        }

                        List<T_GEND_EVALUACION_ARCHIVO> l_Archivo_Evaluacion = new List<T_GEND_EVALUACION_ARCHIVO>();
                        foreach (DataRow dr in ds.Tables[10].Rows)
                        {
                            T_GEND_EVALUACION_ARCHIVO o_Contenido_Dimension_IDE = new T_GEND_EVALUACION_ARCHIVO();
                            o_Contenido_Dimension_IDE.ID_EVALUACION_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_ARCHIVO"]);
                            o_Contenido_Dimension_IDE.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Contenido_Dimension_IDE.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo_Evaluacion.Add(o_Contenido_Dimension_IDE);
                        }
                        o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_ARCHIVO.l_T_GEND_EVALUACION_ARCHIVO = l_Archivo_Evaluacion;

                        o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_RESULTADO.XID_EVALUACION_COMPLEMENTARIA = o_Evaluacion_Complementaria.XID_EVALUACION_COMPLEMENTARIA;
                        o_Evaluacion_Complementaria.o_T_GEND_EVALUACION_RESULTADO.FLG_RESULTADOS = Convert.ToBoolean(Convert.ToInt16(o_Evaluacion_Complementaria.FLG_SATISFACTORIA.ToString().Trim()));

                    }
                    cn.Close();

                    return o_Evaluacion_Complementaria;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion, XElement xEleTripulante, XElement xEleResultado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_insertar_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Evaluacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Evaluacion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Evaluacion*/
                    cmd.Parameters.Add("In_Id_Programacion_IDE", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_PROGRAMACION_IDE;
                    cmd.Parameters.Add("In_Id_Tipo_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_TIPO_EVALUACION;
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_TIPO_CHEQUEO;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_TIPO_LUGAR;                    
                    cmd.Parameters.Add("In_Id_Aerodromo_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_AERODROMO_ORIGEN;
                    cmd.Parameters.Add("In_Id_Aerodromo_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_AERODROMO_FIN;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Evaluacion.FECHA_INSPECCION).Date;
                    cmd.Parameters.Add("In_Observacion_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.OBSERVACION_EVALUACION);
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.FLG_SATISFACTORIA);
                    /*Datos de la Aeronave*/

                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.FLG_VENCIDO_AERONAVE);

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Evaluacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Evaluacion.FEC_REG;

                    cmd.Parameters.Add("In_Observacion_General", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.OBSERVACION_GENERAL);
                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Resultado", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleResultado.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Evaluacion", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Evaluacion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_actualizar_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion, XElement xEleTripulante, XElement xEleResultado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_actualizar_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Datos de la Evaluacion*/
                    cmd.Parameters.Add("In_Id_Eval_Complementaria", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_EVALUACION_COMPLEMENTARIA;
                    cmd.Parameters.Add("In_Id_Tipo_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_TIPO_EVALUACION;
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_TIPO_CHEQUEO;
                    cmd.Parameters.Add("In_Id_Aerodromo_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_AERODROMO_ORIGEN;
                    cmd.Parameters.Add("In_Id_Aerodromo_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_AERODROMO_FIN;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Evaluacion.FECHA_INSPECCION).Date;
                    cmd.Parameters.Add("In_Observacion_Eval", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.OBSERVACION_EVALUACION);
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.FLG_SATISFACTORIA);
                    /*Datos de la Aeronave*/
                    cmd.Parameters.Add("In_Id_Aeronave_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_AERONAVE_EVALUACION;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.o_T_GENM_AERONAVE_EVALUACION.FLG_VENCIDO_AERONAVE);

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Evaluacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Evaluacion.FEC_ACT;

                    cmd.Parameters.Add("In_Observacion_General", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Evaluacion.OBSERVACION_GENERAL);
                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Resultado", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleResultado.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("Id_Evaluacion", cmd.Parameters[2].Value.ToString().Trim());
                    //result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    //result.Add("Id_Evaluacion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_EVALUACION_COMPLEMENTARIA prd_rpt_eval_complementaria(int Id_Evaluacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_rpt_eval_complementaria", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Eval_Complementaria", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Evaluacion;
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion_Complementaria = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Evaluacion_Complementaria = new T_GENM_EVALUACION_COMPLEMENTARIA();
                        o_Evaluacion_Complementaria.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_COMPLEMENTARIA"]);
                        o_Evaluacion_Complementaria.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Evaluacion_Complementaria.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Evaluacion_Complementaria.ID_TIPO_CONFIGURACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONFIGURACION"]);
                    }

                    cn.Close();

                    return o_Evaluacion_Complementaria;
                }
            }
        }

        public List<T_GENM_EVALUACION_COMPLEMENTARIA> prd_rpt_bandeja_eval(int ANIO, int MES_INICIO, int MES_FIN, int USUARIO_EVAL, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_rpt_bandeja_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Eval", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(USUARIO_EVAL);
                    cmd.Parameters.Add("In_Mes_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(MES_INICIO);
                    cmd.Parameters.Add("In_Mes_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(MES_FIN);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(ANIO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Inspector);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_COMPLEMENTARIA> l_GENM_EVALUACION = new List<T_GENM_EVALUACION_COMPLEMENTARIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_COMPLEMENTARIA o_GENM_EVALUACION = new T_GENM_EVALUACION_COMPLEMENTARIA();
                        o_GENM_EVALUACION.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_GENM_EVALUACION.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_GENM_EVALUACION.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]);
                        o_GENM_EVALUACION.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_GENM_EVALUACION.DESC_TIPO_EVALUACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_EVALUACION"]);
                        o_GENM_EVALUACION.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_GENM_EVALUACION.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_EVALUACION.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_GENM_EVALUACION.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_GENM_EVALUACION.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_GENM_EVALUACION.DESC_AERODROMO_INICIO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_INICIO"]);
                        o_GENM_EVALUACION.DESC_AERODROMO_FIN = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_FIN"]);
                        o_GENM_EVALUACION.DESC_MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_GENM_EVALUACION.DESC_FECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        o_GENM_EVALUACION.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        l_GENM_EVALUACION.Add(o_GENM_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_EVALUACION;
                }
            }
        }
        public List<T_GENM_EVALUACION_COMPLEMENTARIA> prd_rpt_evaluaciones(int Id_Persona_Juridica, int Id_Inspector, int Id_Persona_Natural, int Id_Lista, int Id_Tipo_Chequeo, int Id_Estado_Programacion, string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_rpt_evaluaciones", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Inspector);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Lista);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Id_Estado_Programacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Estado_Programacion);
                    cmd.Parameters.Add("In_Id_Tipo_Chequeo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Chequeo);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_COMPLEMENTARIA> l_GENM_EVALUACION = new List<T_GENM_EVALUACION_COMPLEMENTARIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_COMPLEMENTARIA o_GENM_EVALUACION = new T_GENM_EVALUACION_COMPLEMENTARIA();
                        o_GENM_EVALUACION.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_GENM_EVALUACION.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_GENM_EVALUACION.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]);
                        o_GENM_EVALUACION.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_GENM_EVALUACION.DESC_TIPO_EVALUACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_EVALUACION"]);
                        o_GENM_EVALUACION.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_GENM_EVALUACION.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_EVALUACION.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_GENM_EVALUACION.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_GENM_EVALUACION.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_GENM_EVALUACION.DESC_AERODROMO_INICIO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_INICIO"]);
                        o_GENM_EVALUACION.DESC_AERODROMO_FIN = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_FIN"]);
                        o_GENM_EVALUACION.DESC_MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_GENM_EVALUACION.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_GENM_EVALUACION.DESC_FECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        o_GENM_EVALUACION.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        o_GENM_EVALUACION.NOMBRE_EVALUADO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EVALUADO"]);
                        o_GENM_EVALUACION.DESC_ESTADO_EVALUACION = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_EVALUACION"]);
                        o_GENM_EVALUACION.XFECHA_PROGRAMACION = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMACION"]);
                        o_GENM_EVALUACION.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        l_GENM_EVALUACION.Add(o_GENM_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_EVALUACION;
                }
            }
        }

        public Dictionary<string, object> prd_habilitar_evaluacion(T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_habilitar_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Datos de la Evaluacion*/
                    cmd.Parameters.Add("In_Id_Eval_Complementaria", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_EVALUACION_COMPLEMENTARIA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Evaluacion.FEC_ACT;
                    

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

        public List<T_GENM_EVALUACION_COMPLEMENTARIA> prd_rpt_data_evalaucion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_rpt_data_evalaucion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_COMPLEMENTARIA> l_GENM_EVALUACION = new List<T_GENM_EVALUACION_COMPLEMENTARIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_COMPLEMENTARIA o_GENM_EVALUACION = new T_GENM_EVALUACION_COMPLEMENTARIA();
                        o_GENM_EVALUACION.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(dr["ID_PROGRAMACION_IDE"]);
                        o_GENM_EVALUACION.ID_ESTADO_PROGRAMACION = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PROGRAMACION"]);
                        o_GENM_EVALUACION.ID_USUARIO_ACT = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_GENM_EVALUACION.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_COMPLEMENTARIA"]);
                        o_GENM_EVALUACION.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_GENM_EVALUACION.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_EVALUACION.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_GENM_EVALUACION.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_GENM_EVALUACION.DESC_TIPO_EVALUACION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_EVALUACION"]);
                        o_GENM_EVALUACION.DESC_TIPO_CHEQUEO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_CHEQUEO"]);
                        o_GENM_EVALUACION.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]);
                        o_GENM_EVALUACION.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_GENM_EVALUACION.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_GENM_EVALUACION.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_GENM_EVALUACION.DESC_AERODROMO_INICIO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_INICIO"]);
                        o_GENM_EVALUACION.DESC_AERODROMO_FIN = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO_FIN"]);
                        o_GENM_EVALUACION.DESC_MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_GENM_EVALUACION.DESC_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_GENM_EVALUACION.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_GENM_EVALUACION.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_GENM_EVALUACION.DESC_FECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        o_GENM_EVALUACION.NOMBRE_INSTRUCTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSTRUCTOR"]);
                        o_GENM_EVALUACION.NOMBRE_EVALUADO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EVALUADO"]);
                        o_GENM_EVALUACION.DESC_ESTADO_EVALUACION = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_EVALUACION"]);
                        o_GENM_EVALUACION.XFECHA_PROGRAMACION = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMACION"]);
                        o_GENM_EVALUACION.DESC_DIMENSION_IDE = DataUtil.ObjectToStringTryParse(dr["DESC_DIMENSION_IDE"]);
                        o_GENM_EVALUACION.DESC_SUB_DIMENSION_IDE = DataUtil.ObjectToStringTryParse(dr["DESC_SUB_DIMENSION_IDE"]);
                        o_GENM_EVALUACION.DESC_RESULTADO = DataUtil.ObjectToStringTryParse(dr["DESC_RESULTADO"]);
                        o_GENM_EVALUACION.OBSERVACION_EVALUACION = DataUtil.ObjectToStringTryParse(dr["OBS_RESULTADO"]);
                        l_GENM_EVALUACION.Add(o_GENM_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_EVALUACION;
                }
            }
        }

    }
}
