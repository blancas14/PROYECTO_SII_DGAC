using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GENM_DATOS_RAI_DA : BaseConexion
    {
        public T_GENM_DATOS_RAI prd_get_datos_rai(int Id_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_datos_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Rai", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Situacion_Reporte", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario_Boton", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Paso", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Reporte_Rai);
                    cmd.Parameters.Add("Out_Cur_Reporte_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Area_Restrictiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pre_Categorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Ocurrencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Adicional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Area", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ocurrencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Taxonomia_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Taxonomia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trasladar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Edicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Revision", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Capitulo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Numero", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Letra", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Secuencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Det_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                    o_Rai.o_T_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                    o_Rai.o_T_GENM_AERONAVE_RAI = new T_GENM_AERONAVE_RAI();
                    o_Rai.o_T_GENM_AERONAVE_RAI.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();
                    o_Rai.o_T_GENM_ADICIONALES_RAI = new T_GENM_ADICIONALES_RAI();
                    o_Rai.l_T_GENM_ADICIONALES_RAI = new List<T_GENM_ADICIONALES_RAI>();
                    o_Rai.l_T_GEND_ARCHIVO_RAI = new List<T_GEND_ARCHIVO_RAI>();

                    o_Rai.FLG_RAI = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    o_Rai.ID_USUAIO_BOTON = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString().Trim());
                    o_Rai.PASO = DataUtil.ObjectToIntTryParse(cmd.Parameters[3].Value.ToString().Trim());

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.HORA_EXPORTACION = DataUtil.ObjectToStringTryParse(dr["HORA_EXPORTACION"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.HORA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["HORA_REGISTRO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.UBICACION_REGISTRO = DataUtil.ObjectToStringTryParse(dr["UBICACION_REGISTRO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.CODIGO_ERROR = DataUtil.ObjectToIntTryParse(dr["CODIGO_ERROR"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.IPM = DataUtil.ObjectToStringTryParse(dr["IPM"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.REMITENTE = DataUtil.ObjectToStringTryParse(dr["REMITENTE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.PRI = DataUtil.ObjectToStringTryParse(dr["PRI"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.FT = DataUtil.ObjectToStringTryParse(dr["FT"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE = DataUtil.ObjectToStringTryParse(dr["OPERADOR_AERONAVE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["TIPO_AERONAVE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.PILOTO_MANDO = DataUtil.ObjectToStringTryParse(dr["PILOTO_MANDO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.PERSONAS_BORDO = DataUtil.ObjectToStringTryParse(dr["PERSONAS_BORDO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_EVENTO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["INFORMACION_ADICIONAL"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO = DataUtil.ObjectToStringTryParse(dr["HORA_FECHA_EVENTO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE = DataUtil.ObjectToStringTryParse(dr["NOMBRE_APELLIDO_MENSAJE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.TIPO_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["TIPO_SUPERVISOR"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_APELLIDO_EVENTO"]);
                    }

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["OACI"]) + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_AERODROMO.Add(o_Aerodromo);
                    }
                    o_Rai.o_T_GENM_AERONAVE_RAI.T_MAE_AERODROMO = l_MAE_AERODROMO;


                    List<T_MAE_TIPO_LICENCIA> l_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Rai.o_T_GENM_AERONAVE_RAI.o_T_GENM_LICENCIA_RAI.l_T_MAE_TIPO_LICENCIA = l_Tipo_Licencia;

                    List<T_MAE_AREA_RESTRICTIVA_RAI> l_Area_Restrictiva = new List<T_MAE_AREA_RESTRICTIVA_RAI>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AREA_RESTRICTIVA_RAI o_Area_Restrictiva = new T_MAE_AREA_RESTRICTIVA_RAI();
                        o_Area_Restrictiva.XID_AREA_RESTRICTIVA_RAI = CShrapEncryption.EncryptString(dr["ID_AREA_RESTRICTIVA_RAI"].ToString(), VariablesWeb.AuthKey);
                        o_Area_Restrictiva.ID_AREA_RESTRICTIVA_RAI = DataUtil.ObjectToIntTryParse(dr["ID_AREA_RESTRICTIVA_RAI"]);
                        o_Area_Restrictiva.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Area_Restrictiva.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Area_Restrictiva.XID_AREA_CT = DataUtil.ObjectToStringTryParse(dr["ID_AREA_RESTRICTIVA_RAI"]) + "^" + DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]);
                        l_Area_Restrictiva.Add(o_Area_Restrictiva);
                    }
                    o_Rai.l_T_MAE_AREA_RESTRICTIVA_RAI = l_Area_Restrictiva;

                    List<T_MAE_PRECATEGORIZACION_RAI> l_Pre_Categorizacion = new List<T_MAE_PRECATEGORIZACION_RAI>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_PRECATEGORIZACION_RAI o_Pre_Categorizacion = new T_MAE_PRECATEGORIZACION_RAI();
                        o_Pre_Categorizacion.XID_PRECATEGORIZACION_RAI = CShrapEncryption.EncryptString(dr["ID_PRECATEGORIZACION_RAI"].ToString(), VariablesWeb.AuthKey);
                        o_Pre_Categorizacion.ID_PRECATEGORIZACION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_PRECATEGORIZACION_RAI"]);
                        o_Pre_Categorizacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Pre_Categorizacion.Add(o_Pre_Categorizacion);
                    }
                    o_Rai.l_T_MAE_PRECATEGORIZACION_RAI = l_Pre_Categorizacion;

                    List<T_MAE_TIPO_OCURRENCIA_RAI> l_Tipo_Ocurrencia = new List<T_MAE_TIPO_OCURRENCIA_RAI>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_OCURRENCIA_RAI o_Tipo_Ocurrencia = new T_MAE_TIPO_OCURRENCIA_RAI();
                        o_Tipo_Ocurrencia.XID_TIPO_OCURRENCIA_RAI = CShrapEncryption.EncryptString(dr["ID_TIPO_OCURRENCIA_RAI"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Ocurrencia.ID_TIPO_OCURRENCIA_RAI = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OCURRENCIA_RAI"]);
                        o_Tipo_Ocurrencia.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Tipo_Ocurrencia.Add(o_Tipo_Ocurrencia);
                    }
                    o_Rai.l_T_MAE_TIPO_OCURRENCIA_RAI = l_Tipo_Ocurrencia;

                    List<T_MAE_FASE_VUELO_RAI> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO_RAI>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_FASE_VUELO_RAI o_Fase_Vuelo = new T_MAE_FASE_VUELO_RAI();
                        o_Fase_Vuelo.XID_FASE_VUELO_RAI = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO_RAI"].ToString(), VariablesWeb.AuthKey);
                        o_Fase_Vuelo.ID_FASE_VUELO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO_RAI"]);
                        o_Fase_Vuelo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }
                    o_Rai.l_T_MAE_FASE_VUELO_RAI = l_Fase_Vuelo;

                    List<T_MAE_TAXONOMIA_SUCESO> l_Taxonomia_Suceso = new List<T_MAE_TAXONOMIA_SUCESO>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_TAXONOMIA_SUCESO o_Taxonomia_Suceso = new T_MAE_TAXONOMIA_SUCESO();
                        o_Taxonomia_Suceso.XID_TAXONOMIA_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TAXONOMIA_SUCESO"]), VariablesWeb.AuthKey);
                        o_Taxonomia_Suceso.ID_TAXONOMIA_SUCESO = DataUtil.ObjectToInt(dr["ID_TAXONOMIA_SUCESO"]);
                        o_Taxonomia_Suceso.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        o_Taxonomia_Suceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Taxonomia_Suceso.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        l_Taxonomia_Suceso.Add(o_Taxonomia_Suceso);
                    }
                    o_Rai.l_T_MAE_TAXONOMIA_SUCESO = l_Taxonomia_Suceso;

                    List<string> l_Trasladar = new List<string>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        l_Trasladar.Add(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]));
                    }
                    o_Rai.l_ID_TRASLADAR_CT = l_Trasladar;


                    List<T_MAE_RAP_RAI> l_Rap_Rai = new List<T_MAE_RAP_RAI>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_MAE_RAP_RAI o_Rap_Rai = new T_MAE_RAP_RAI();
                        o_Rap_Rai.XID_RAP_RAI = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_RAP_RAI"]), VariablesWeb.AuthKey);
                        o_Rap_Rai.ID_RAP_RAI = DataUtil.ObjectToIntTryParse(dr["ID_RAP_RAI"]);
                        o_Rap_Rai.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Rap_Rai.Add(o_Rap_Rai);
                    }
                    o_Rai.l_T_MAE_RAP_RAI = l_Rap_Rai;

                    List<T_MAE_EDICION_RAP> l_Edicion_Rap = new List<T_MAE_EDICION_RAP>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_MAE_EDICION_RAP o_Edicion_Rap = new T_MAE_EDICION_RAP();
                        o_Edicion_Rap.XID_EDICION_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_EDICION_RAP"]), VariablesWeb.AuthKey);
                        o_Edicion_Rap.ID_EDICION_RAP = DataUtil.ObjectToIntTryParse(dr["ID_EDICION_RAP"]);
                        o_Edicion_Rap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Edicion_Rap.Add(o_Edicion_Rap);
                    }
                    o_Rai.l_T_MAE_EDICION_RAP = l_Edicion_Rap;

                    List<T_MAE_REVISION_RAP> l_Revision_Rap = new List<T_MAE_REVISION_RAP>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_MAE_REVISION_RAP o_Revision_Rap = new T_MAE_REVISION_RAP();
                        o_Revision_Rap.XID_REVISION_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_REVISION_RAP"]), VariablesWeb.AuthKey);
                        o_Revision_Rap.ID_REVISION_RAP = DataUtil.ObjectToIntTryParse(dr["ID_REVISION_RAP"]);
                        o_Revision_Rap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Revision_Rap.Add(o_Revision_Rap);
                    }
                    o_Rai.l_T_MAE_REVISION_RAP = l_Revision_Rap;

                    List<T_MAE_CAPITULO_RAP> l_Capitulo_Rap = new List<T_MAE_CAPITULO_RAP>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_CAPITULO_RAP o_Capitulo_Rap = new T_MAE_CAPITULO_RAP();
                        o_Capitulo_Rap.XID_CAPITULO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_CAPITULO_RAP"]), VariablesWeb.AuthKey);
                        o_Capitulo_Rap.ID_CAPITULO_RAP = DataUtil.ObjectToIntTryParse(dr["ID_CAPITULO_RAP"]);
                        o_Capitulo_Rap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Capitulo_Rap.Add(o_Capitulo_Rap);
                    }
                    o_Rai.l_T_MAE_CAPITULO_RAP = l_Capitulo_Rap;

                    List<T_MAE_NUMERO_RAP> l_Numero_Rap = new List<T_MAE_NUMERO_RAP>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_NUMERO_RAP o_Numero_Rap = new T_MAE_NUMERO_RAP();
                        o_Numero_Rap.XID_NUMERO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_NUMERO_RAP"]), VariablesWeb.AuthKey);
                        o_Numero_Rap.ID_NUMERO_RAP = DataUtil.ObjectToIntTryParse(dr["ID_NUMERO_RAP"]);
                        o_Numero_Rap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Numero_Rap.Add(o_Numero_Rap);
                    }
                    o_Rai.l_T_MAE_NUMERO_RAP = l_Numero_Rap;

                    List<T_MAE_LETRA_RAP> l_Letra_Rap = new List<T_MAE_LETRA_RAP>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_LETRA_RAP o_Letra_Rap = new T_MAE_LETRA_RAP();
                        o_Letra_Rap.XID_LETRA_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LETRA_RAP"]), VariablesWeb.AuthKey);
                        o_Letra_Rap.ID_LETRA_RAP = DataUtil.ObjectToIntTryParse(dr["ID_LETRA_RAP"]);
                        o_Letra_Rap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Letra_Rap.Add(o_Letra_Rap);
                    }
                    o_Rai.l_T_MAE_LETRA_RAP = l_Letra_Rap;

                    List<T_MAE_SECUENCIA_RAP> l_Secuencia_Rap = new List<T_MAE_SECUENCIA_RAP>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_MAE_SECUENCIA_RAP o_Secuencia_Rap = new T_MAE_SECUENCIA_RAP();
                        o_Secuencia_Rap.XID_SECUENCIA_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_SECUENCIA_RAP"]), VariablesWeb.AuthKey);
                        o_Secuencia_Rap.ID_SECUENCIA_RAP = DataUtil.ObjectToIntTryParse(dr["ID_SECUENCIA_RAP"]);
                        o_Secuencia_Rap.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Secuencia_Rap.Add(o_Secuencia_Rap);
                    }
                    o_Rai.l_T_MAE_SECUENCIA_RAP = l_Secuencia_Rap;

                    List<T_GEND_DET_RAP_RAI> l_Datos_Rap = new List<T_GEND_DET_RAP_RAI>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GEND_DET_RAP_RAI o_Datos_Rap = new T_GEND_DET_RAP_RAI();
                        o_Datos_Rap.XID_DET_RAP_RAI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DET_RAP_RAI"]), VariablesWeb.AuthKey);
                        o_Datos_Rap.ID_RAP_RAI = DataUtil.ObjectToIntTryParse(dr["ID_RAP_RAI"]);
                        o_Datos_Rap.ID_EDICION_RAP = DataUtil.ObjectToIntTryParse(dr["ID_EDICION_RAP"]);
                        o_Datos_Rap.ID_REVISION_RAP = DataUtil.ObjectToIntTryParse(dr["ID_REVISION_RAP"]);
                        o_Datos_Rap.ID_CAPITULO_RAP = DataUtil.ObjectToIntTryParse(dr["ID_CAPITULO_RAP"]);
                        o_Datos_Rap.ID_NUMERO_I_RAP = DataUtil.ObjectToIntTryParse(dr["ID_NUMERO_I_RAP"]);
                        o_Datos_Rap.PUNTO_RAP = DataUtil.ObjectToStringTryParse(dr["PUNTO_RAP"]);
                        o_Datos_Rap.ID_NUMERO_F_RAP = DataUtil.ObjectToIntTryParse(dr["ID_NUMERO_F_RAP"]);
                        o_Datos_Rap.ID_LETRA_RAP = DataUtil.ObjectToIntTryParse(dr["ID_LETRA_RAP"]);
                        o_Datos_Rap.ID_SECUENCIA_RAP = DataUtil.ObjectToIntTryParse(dr["ID_SECUENCIA_RAP"]);
                        l_Datos_Rap.Add(o_Datos_Rap);
                    }
                    o_Rai.l_T_GEND_DET_RAP_RAI = l_Datos_Rap;

                    o_Rai.FLG_OCURRENCIA = true;
                    o_Rai.o_T_GENM_AERONAVE_RAI.FLG_ORIGEN = true;
                    o_Rai.o_T_GENM_AERONAVE_RAI.FLG_DESTINO = true;




                    if (o_Rai.FLG_RAI)
                    {
                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {
                            o_Rai.XID_DATOS_RAI = CShrapEncryption.EncryptString(dr["ID_DATOS_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Rai.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                            o_Rai.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                            o_Rai.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                            o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                            o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                            o_Rai.DESC_MOTIVO = DataUtil.ObjectToStringTryParse(dr["DESC_MOTIVO"]);
                            o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["LUGAR_OCURRENCIA"]);
                            o_Rai.XID_PRECATEGORIZACION_RAI = CShrapEncryption.EncryptString(dr["ID_PRECATEGORIZACION_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Rai.XID_FASE_VUELO_RAI = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Rai.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(dr["FLG_DATA_AIR_PILOT"]);
                            o_Rai.FLG_OCURRENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_OCURRENCIA"]));
                            o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_OCURRENCIA"]);
                            o_Rai.ID_SITUACION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_RAI"]);
                            o_Rai.ID_ESTADO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RAI"]);
                        }

                        List<T_GENM_ADICIONALES_RAI> l_Datos_Adicionales = new List<T_GENM_ADICIONALES_RAI>();
                        foreach (DataRow dr in ds.Tables[8].Rows)
                        {
                            T_GENM_ADICIONALES_RAI o_Datos_Adicionales = new T_GENM_ADICIONALES_RAI();
                            o_Datos_Adicionales.XID_ADICIONALES_RAI = CShrapEncryption.EncryptString(dr["ID_ADICIONALES_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Datos_Adicionales.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                            o_Datos_Adicionales.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                            l_Datos_Adicionales.Add(o_Datos_Adicionales);
                        }
                        o_Rai.l_T_GENM_ADICIONALES_RAI = l_Datos_Adicionales;


                        List<T_GEND_ARCHIVO_RAI> l_Archivo = new List<T_GEND_ARCHIVO_RAI>();
                        foreach (DataRow dr in ds.Tables[9].Rows)
                        {
                            T_GEND_ARCHIVO_RAI o_Archivo = new T_GEND_ARCHIVO_RAI();
                            o_Archivo.XID_ARCHIVO_RAI = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_RAI"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Rai.l_T_GEND_ARCHIVO_RAI = l_Archivo;


                        List<string> l_Area = new List<string>();
                        foreach (DataRow dr in ds.Tables[10].Rows)
                        {
                            l_Area.Add(DataUtil.ObjectToStringTryParse(dr["ID_AREA_RESTRICTIVA_RAI"]) + "^" + DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]));
                        }
                        o_Rai.l_ID_AREA_RESTRICTIVA_RAI = l_Area;

                        List<string> l_Ocurrencia = new List<string>();
                        foreach (DataRow dr in ds.Tables[11].Rows)
                        {
                            l_Ocurrencia.Add(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_OCURRENCIA_RAI"]));
                        }
                        o_Rai.l_ID_TIPO_OCURRENCIA_RAI = l_Ocurrencia;

                        List<string> l_Taxonomia = new List<string>();
                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            l_Taxonomia.Add(DataUtil.ObjectToStringTryParse(dr["ID_TAXONOMIA_SUCESO"]));
                        }
                        o_Rai.l_ID_TAXONOMIA_SUCESO = l_Taxonomia;

                        cn.Close();
                    }
                    else
                    {

                        o_Rai.l_ID_AREA_RESTRICTIVA_RAI = o_Rai.l_T_MAE_AREA_RESTRICTIVA_RAI
                            .Where(area => o_Rai.l_ID_TRASLADAR_CT.Contains(area.ID_COORDINACION_TECNICA.ToString()))
                            .Select(area => area.XID_AREA_CT)
                            .ToList();
                        o_Rai.ID_SITUACION_RAI = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString().Trim());

                    }

                    o_Rai.o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL = o_Rai.l_T_GENM_ADICIONALES_RAI.Count() > 0 ? o_Rai.l_T_GENM_ADICIONALES_RAI[0].OBS_ADICIONAL : o_Rai.o_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL;

                    return o_Rai;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico, XElement xEleDatosRap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_insertar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Datos_Rai", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Situacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_SITUACION_RAI;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERFIL;
                    /*Datos del Notificador*/
                    cmd.Parameters.Add("In_Xml_Notificador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleNotificador.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Rap*/
                    cmd.Parameters.Add("In_Xml_Rap", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosRap.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Datos_Rai", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_update_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_update_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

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

                    return result;


                }
            }

        }

        public List<T_GENM_DATOS_RAI> prd_sel_pag_bandeja_rai(int Id_Usuario, int Id_Ct, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_sel_pag_bandeja_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Usuario);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ct);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_RAI> SucesoNO = new List<T_GENM_DATOS_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                        o_Rai.XID_DATOS_RAI = CShrapEncryption.EncryptString(dr["ID_DATOS_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Rai.ID_SITUACION_NOTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_NOTIFICACION"]);
                        o_Rai.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_RAI"]);
                        o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(dr["ID_REPORTE_RAI"]);
                        o_Rai.IDENTIFICADOR = DataUtil.ObjectToIntTryParse(dr["IDENTIFICADOR"]);
                        o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_Rai.FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_Rai.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Rai.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        SucesoNO.Add(o_Rai);
                    }

                    cn.Close();
                    return SucesoNO;
                }
            }
        }

        public bool prd_actualiza_recepcion(T_GENM_DATOS_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_actualiza_recepcion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.IDENTIFICADOR;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));


                }
            }

        }

        public Dictionary<string, object> prd_baja_rai(T_GENM_DATOS_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_baja_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_ACT;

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


        public Dictionary<string, object> prd_save_procesar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_save_procesar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Desc_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.DESC_MOTIVO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Situacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_SITUACION_RAI;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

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

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_save_desaprobar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_save_desaprobar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Desc_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.DESC_MOTIVO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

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

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_save_habilitar_rai(T_GENM_DATOS_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_save_habilitar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_ACT;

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

        public T_GENM_DATOS_RAI prd_rpt_rai(string str_fec_ini, string str_fec_fin, string Id_Area, string Id_Situacion, string Id_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_rpt_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Area", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Area.Equals(string.Empty) ? "0" : Id_Area;
                    cmd.Parameters.Add("In_Situacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Situacion.Equals(string.Empty) ? "0" : Id_Situacion;
                    cmd.Parameters.Add("In_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Estado.Equals(string.Empty) ? "0" : Id_Estado;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DATOS_RAI o_Data_Rai = new T_GENM_DATOS_RAI();

                    List<T_GENM_DATOS_RAI> l_Data = new List<T_GENM_DATOS_RAI>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_RAI o_Data = new T_GENM_DATOS_RAI();
                        o_Data.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(dr["ID_REPORTE_RAI"]);
                        o_Data.FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["FECHA_HORA_RAI"]);
                        o_Data.DEPENDENCIA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["DEPENDENCIA_OCURRENCIA"]);
                        o_Data.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_Data.MATRICULA_RAI = DataUtil.ObjectToStringTryParse(dr["MATRICULA_RAI"]);
                        o_Data.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["EMPRESA_RAI"]);
                        l_Data.Add(o_Data);
                    }
                    o_Data_Rai.l_T_GENM_DATOS_RAI = l_Data;


                    cn.Close();
                    return o_Data_Rai;
                }
            }
        }

        public T_GENM_DATOS_RAI prd_view_datos_rai(int Id_Reporte_Rai, int Id_Identificador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_view_datos_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Identificador", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Mensaje", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Identificador);
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Reporte_Rai);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
                    cmd.Parameters.Add("Out_Cur_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_AeroLic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Adicional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Area", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ocurrencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Reporte_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Taxonomia_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Taxonomia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                    o_Rai.o_T_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                    o_Rai.o_T_GENM_AERONAVE_RAI = new T_GENM_AERONAVE_RAI();
                    o_Rai.o_T_GENM_AERONAVE_RAI.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();
                    o_Rai.o_T_GENM_ADICIONALES_RAI = new T_GENM_ADICIONALES_RAI();
                    o_Rai.l_T_GENM_ADICIONALES_RAI = new List<T_GENM_ADICIONALES_RAI>();
                    o_Rai.l_T_GEND_ARCHIVO_RAI = new List<T_GEND_ARCHIVO_RAI>();


                    o_Rai.IDENTIFICADOR = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                    o_Rai.FLG_MENSAJE = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim().Split('^')[0]);
                    o_Rai.FLG_SITUACION = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim().Split('^')[1]);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Rai.XID_DATOS_RAI = CShrapEncryption.EncryptString(dr["ID_DATOS_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Rai.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Rai.FECHA_SUCESO = DataUtil.ObjectToDateTimeNull(dr["FECHA_SUCESO"]);
                        o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dr["HORA_SUCESO"]);
                        o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_Rai.DESC_MOTIVO = DataUtil.ObjectToStringTryParse(dr["DESC_MOTIVO"]);
                        o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["LUGAR_OCURRENCIA"]);
                        o_Rai.XID_PRECATEGORIZACION_RAI = CShrapEncryption.EncryptString(dr["ID_PRECATEGORIZACION_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.XID_FASE_VUELO_RAI = CShrapEncryption.EncryptString(dr["ID_FASE_VUELO_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(dr["FLG_DATA_AIR_PILOT"]);
                        o_Rai.FLG_OCURRENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_OCURRENCIA"]));
                        o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_OCURRENCIA"]);
                        o_Rai.ID_SITUACION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_RAI"]);
                        o_Rai.ID_ESTADO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RAI"]);
                        o_Rai.DESC_PRECATEGORIZACION = DataUtil.ObjectToStringTryParse(dr["DESC_PRECATEGORIZACION"]);
                        o_Rai.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_Rai.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);

                    }

                    List<T_GENM_AERONAVE_RAI> l_Dato_Basico = new List<T_GENM_AERONAVE_RAI>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        o_Datos_Basico.XID_AERONAVE_RAI = CShrapEncryption.EncryptString(dr["ID_AERONAVE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                        o_Datos_Basico.XID_MODELO_PA = DataUtil.NullString(dr["ID_MODELO_PA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_ORIGEN"]);
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_DESTINO"]);
                        o_Datos_Basico.XID_FABRICANTE_PA = DataUtil.NullString(dr["ID_FABRICANTE_PA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_EMPRESA"]);
                        o_Datos_Basico.FLG_MATRICULA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MATRICULA_DGAC"].ToString().Trim()));
                        o_Datos_Basico.FLG_ORIGEN = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIGEN"].ToString().Trim()));
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_Datos_Basico.FLG_DESTINO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DESTINO"].ToString().Trim()));
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(dr["NRO_PASAJERO"]);
                        o_Datos_Basico.XID_LICENCIA_RAI = DataUtil.NullString(dr["ID_LICENCIA_RAI"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_LICENCIA_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LICENCIA"]);
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LICENCIA"]);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_LICENCIA"]);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        l_Dato_Basico.Add(o_Datos_Basico);
                    }

                    o_Rai.l_Datos_Basico_Aero_Lic = l_Dato_Basico;

                    List<T_GENM_ADICIONALES_RAI> l_Datos_Adicionales = new List<T_GENM_ADICIONALES_RAI>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_ADICIONALES_RAI o_Datos_Adicionales = new T_GENM_ADICIONALES_RAI();
                        o_Datos_Adicionales.XID_ADICIONALES_RAI = CShrapEncryption.EncryptString(dr["ID_ADICIONALES_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Adicionales.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                        o_Datos_Adicionales.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                        l_Datos_Adicionales.Add(o_Datos_Adicionales);
                    }
                    o_Rai.l_T_GENM_ADICIONALES_RAI = l_Datos_Adicionales;
                    o_Rai.o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL = l_Datos_Adicionales.Count() > 0 ? l_Datos_Adicionales[0].OBS_ADICIONAL : "";


                    List<T_GEND_ARCHIVO_RAI> l_Archivo = new List<T_GEND_ARCHIVO_RAI>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GEND_ARCHIVO_RAI o_Archivo = new T_GEND_ARCHIVO_RAI();
                        o_Archivo.XID_ARCHIVO_RAI = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Archivo.ID_ARCHIVO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_RAI"]);
                        o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        l_Archivo.Add(o_Archivo);
                    }
                    o_Rai.l_T_GEND_ARCHIVO_RAI = l_Archivo;

                    List<string> l_Area = new List<string>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Area.Add(DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]));
                    }
                    o_Rai.l_ID_AREA_RESTRICTIVA_RAI = l_Area;

                    List<string> l_Ocurrencia = new List<string>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_Ocurrencia.Add(DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]));
                    }
                    o_Rai.l_ID_TIPO_OCURRENCIA_RAI = l_Ocurrencia;

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_ARCHIVO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.HORA_EXPORTACION = DataUtil.ObjectToStringTryParse(dr["HORA_EXPORTACION"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.HORA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["HORA_REGISTRO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.UBICACION_REGISTRO = DataUtil.ObjectToStringTryParse(dr["UBICACION_REGISTRO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.CODIGO_ERROR = DataUtil.ObjectToIntTryParse(dr["CODIGO_ERROR"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.IPM = DataUtil.ObjectToStringTryParse(dr["IPM"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.REMITENTE = DataUtil.ObjectToStringTryParse(dr["REMITENTE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.PRI = DataUtil.ObjectToStringTryParse(dr["PRI"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.FT = DataUtil.ObjectToStringTryParse(dr["FT"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE = DataUtil.ObjectToStringTryParse(dr["OPERADOR_AERONAVE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["TIPO_AERONAVE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dr["NUMERO_VUELO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.PILOTO_MANDO = DataUtil.ObjectToStringTryParse(dr["PILOTO_MANDO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.PERSONAS_BORDO = DataUtil.ObjectToStringTryParse(dr["PERSONAS_BORDO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_EVENTO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["INFORMACION_ADICIONAL"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO = DataUtil.ObjectToStringTryParse(dr["HORA_FECHA_EVENTO"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE = DataUtil.ObjectToStringTryParse(dr["NOMBRE_APELLIDO_MENSAJE"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.TIPO_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["TIPO_SUPERVISOR"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_SUPERVISOR"]);
                        o_Rai.o_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_APELLIDO_EVENTO"]);
                    }

                    List<T_MAE_TAXONOMIA_SUCESO> l_Taxonomia_Suceso = new List<T_MAE_TAXONOMIA_SUCESO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TAXONOMIA_SUCESO o_Taxonomia_Suceso = new T_MAE_TAXONOMIA_SUCESO();
                        o_Taxonomia_Suceso.XID_TAXONOMIA_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TAXONOMIA_SUCESO"]), VariablesWeb.AuthKey);
                        o_Taxonomia_Suceso.ID_TAXONOMIA_SUCESO = DataUtil.ObjectToInt(dr["ID_TAXONOMIA_SUCESO"]);
                        o_Taxonomia_Suceso.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        o_Taxonomia_Suceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Taxonomia_Suceso.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        l_Taxonomia_Suceso.Add(o_Taxonomia_Suceso);
                    }
                    o_Rai.l_T_MAE_TAXONOMIA_SUCESO = l_Taxonomia_Suceso;

                    List<string> l_Taxonomia = new List<string>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_Taxonomia.Add(DataUtil.ObjectToStringTryParse(dr["CODIGO"]));
                    }
                    o_Rai.l_ID_TAXONOMIA_SUCESO = l_Taxonomia;

                    cn.Close();

                    return o_Rai;
                }
            }
        }

        public T_GENM_DATOS_RAI prd_get_filtro_rai()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_filtro_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Area", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Situacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DATOS_RAI o_Data_Rai = new T_GENM_DATOS_RAI();

                    List<T_MAE_AREA_RESTRICTIVA_RAI> l_Area = new List<T_MAE_AREA_RESTRICTIVA_RAI>();
                    l_Area.Add(
                            new T_MAE_AREA_RESTRICTIVA_RAI()
                            {
                                ID_AREA_RESTRICTIVA_RAI = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AREA_RESTRICTIVA_RAI o_Data = new T_MAE_AREA_RESTRICTIVA_RAI();
                        o_Data.ID_AREA_RESTRICTIVA_RAI = DataUtil.ObjectToIntTryParse(dr["ID_AREA_RESTRICTIVA_RAI"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Area.Add(o_Data);
                    }
                    o_Data_Rai.l_T_MAE_AREA_RESTRICTIVA_RAI = l_Area;

                    List<T_MAE_SITUACION_RAI> l_Situacion = new List<T_MAE_SITUACION_RAI>();
                    l_Situacion.Add(
                            new T_MAE_SITUACION_RAI()
                            {
                                ID_SITUACION_RAI = 0,
                                XID_SITUACION_RAI = "0",
                                DESCRIPCION = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_SITUACION_RAI o_Data = new T_MAE_SITUACION_RAI();
                        o_Data.ID_SITUACION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_RAI"]);
                        o_Data.XID_SITUACION_RAI = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Situacion.Add(o_Data);
                    }
                    o_Data_Rai.l_T_MAE_SITUACION_RAI = l_Situacion;

                    List<T_MAE_ESTADO_RAI> l_Estado = new List<T_MAE_ESTADO_RAI>();
                    l_Estado.Add(
                            new T_MAE_ESTADO_RAI()
                            {
                                ID_ESTADO_RAI = 0,
                                XID_ESTADO_RAI = "0",
                                DESCRIPCION = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ESTADO_RAI o_Data = new T_MAE_ESTADO_RAI();
                        o_Data.ID_ESTADO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RAI"]);
                        o_Data.XID_ESTADO_RAI = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado.Add(o_Data);
                    }
                    o_Data_Rai.l_T_MAE_ESTADO_RAI = l_Estado;


                    cn.Close();
                    return o_Data_Rai;
                }
            }
        }

        public Dictionary<string, object> prd_update_rai_adrep(T_GENM_DATOS_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_update_rai_adrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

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

        public Dictionary<string, object> prd_gestionar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_gestionar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Datos_Rai", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Desc_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.DESC_MOTIVO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Situacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_SITUACION_RAI;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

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
                    result.Add("Id_Datos_Rai", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public Dictionary<string, object> prd_actualiza_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_actualiza_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Datos_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_DATOS_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Desc_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.DESC_MOTIVO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Situacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_SITUACION_RAI;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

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

                    return result;


                }
            }

        }
        public List<T_GENM_DATOS_RAI> prd_sel_pag_band_rai(int Id_Usuario, int Id_Ct, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_sel_pag_band_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Usuario);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ct);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_RAI> SucesoNO = new List<T_GENM_DATOS_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                        o_Rai.XID_DATOS_RAI = CShrapEncryption.EncryptString(dr["ID_DATOS_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Rai.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Rai.ID_SITUACION_NOTIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_NOTIFICACION"]);
                        o_Rai.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_RAI"]);
                        o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(dr["ID_REPORTE_RAI"]);
                        o_Rai.IDENTIFICADOR = DataUtil.ObjectToIntTryParse(dr["IDENTIFICADOR"]);
                        o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dr["OBS_SUCESO"]);
                        o_Rai.FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["FECHA_SUCESO"]);
                        o_Rai.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        o_Rai.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        SucesoNO.Add(o_Rai);
                    }

                    cn.Close();
                    return SucesoNO;
                }
            }
        }

        public bool prd_update_recepcion(T_GENM_DATOS_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_update_recepcion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Identificador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.IDENTIFICADOR;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));


                }
            }

        }

        public Dictionary<string, object> prd_save_trasladar_rai(T_GENM_DATOS_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_save_trasladar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Area_Restrictiva", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_AREA_RESTRICTIVA_RAI_l;
                    //cmd.Parameters.Add("In_Id_Situacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_SITUACION_RAI;
                    //cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERFIL;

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

        public Dictionary<string, object> prd_finalizar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico, XElement xEleDatosRap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_finalizar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Datos_Rai", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Fecha_Suceso", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Rai.FECHA_SUCESO).Date;
                    cmd.Parameters.Add("In_Hora_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.HORA_SUCESO;
                    cmd.Parameters.Add("In_Lugar_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Id_Lugar_Ocurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_LUGAR_OCURRENCIA;
                    cmd.Parameters.Add("In_Flg_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Rai.FLG_OCURRENCIA).ToLower();
                    cmd.Parameters.Add("In_Obs_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.OBS_SUCESO;
                    cmd.Parameters.Add("In_Desc_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.DESC_MOTIVO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_FASE_VUELO_RAI;
                    cmd.Parameters.Add("In_Id_Pre_Categorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PRECATEGORIZACION_RAI;
                    cmd.Parameters.Add("In_Id_Tipo_Ocurrencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TIPO_OCURRENCIA_RAI_l;
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_TAXONOMIA_SUCESO_l;
                    cmd.Parameters.Add("In_Id_Situacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_SITUACION_RAI;
                    cmd.Parameters.Add("In_Id_Estado_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_ESTADO_RAI;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERFIL;

                    /*Datos del Notificador*/
                    cmd.Parameters.Add("In_Xml_Notificador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleNotificador.ToString();

                    /*Datos Basico*/
                    cmd.Parameters.Add("In_Xml_Basico", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosBasico.ToString();

                    /*Datos Rap*/
                    cmd.Parameters.Add("In_Xml_Rap", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDatosRap.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Datos_Rai", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public string prd_correo_trasladar_rai(int Id_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_correo_trasladar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Reporte_Rai;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return DataUtil.ObjectToStringTryParse(cmd.Parameters[0].Value.ToString());


                }
            }
        }
        public string prd_correo_finaliza_rai(int Id_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_correo_finaliza_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Reporte_Rai;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    return DataUtil.ObjectToStringTryParse(cmd.Parameters[0].Value.ToString());


                }
            }
        }

    }
}
