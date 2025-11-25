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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PERMISO_VUELO_AUT_DA : BaseConexion
    {
        public T_GENM_PERMISO_VUELO_AUT PRD_MSELECT_PERMISO_VUELO_AUT(T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_PERMISO_VUELO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cont_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XCONT_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PermisoVuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Permiso_OperacionAut", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_OperacionAeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Personal_PermisoAut", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Adjunto_Aut", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_File_Permiso_Aut", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Concepto_Tupa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ruta_Permiso_Aut", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Operador_Aut", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_PERMISO_VUELO_AUT o_TGENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();

                    o_TGENM_PERMISO_VUELO_AUT.OUT_FLG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_TGENM_PERMISO_VUELO_AUT.OUT_MESSAGE = cmd.Parameters[2].Value.ToString().Trim();

                    if (o_TGENM_PERMISO_VUELO_AUT.OUT_FLG_RESULT)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            //DATOS CABECERA DEL PERMISO
                            o_TGENM_PERMISO_VUELO_AUT.ID_PERMISO_VUELO = Convert.ToInt32(dr["ID_PERMISO_VUELO"].ToString());
                            o_TGENM_PERMISO_VUELO_AUT.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                            o_TGENM_PERMISO_VUELO_AUT.DIAS_OPERACION = dr["CANT_DIAS_OPERACION"].ToString();

                            o_TGENM_PERMISO_VUELO_AUT.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FEC_SOL_INICIO"].ToString());
                            o_TGENM_PERMISO_VUELO_AUT.XFECHA_FIN = DataUtil.DateToStrDMY(dr["FEC_SOL_FIN"].ToString());

                            o_TGENM_PERMISO_VUELO_AUT.STR_FEC_SOLICITUD = dr["STR_FEC_SOLICITUD"].ToString();
                            o_TGENM_PERMISO_VUELO_AUT.FLG_DOC_OBRA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DOC_OBRA_DGAC"].ToString()));
                            o_TGENM_PERMISO_VUELO_AUT.STR_DOC_OBRA_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DOC_OBRA_DGAC"].ToString())) == true ? "SI" : "NO";

                            o_TGENM_PERMISO_VUELO_AUT.DESC_MOTIVO_VUELO = DataUtil.NullString(dr["DESC_MOTIVO_VUELO"]);
                            o_TGENM_PERMISO_VUELO_AUT.NRO_PASAJEROS = DataUtil.NullString(dr["NRO_PASAJEROS"]);
                            o_TGENM_PERMISO_VUELO_AUT.DESC_MERCANCIAS_PELIGROSAS = DataUtil.NullString(dr["DESC_MERCANCIAS_PELIGROSAS"]);
                            o_TGENM_PERMISO_VUELO_AUT.DESC_ADELANTO_DEMORA = DataUtil.NullString(dr["DESC_ADELANTO_DEMORA"]);
                            o_TGENM_PERMISO_VUELO_AUT.DESC_TIPO_SOLICITUD = DataUtil.NullString(dr["DESC_TIPO_SOLICITUD"]);
                            o_TGENM_PERMISO_VUELO_AUT.OBS_PERMISO_VUELO = DataUtil.NullString(dr["OBS_PERMISO_VUELO"]);
                            o_TGENM_PERMISO_VUELO_AUT.FLG_AUT_FLOTA_AERONAVE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AUT_FLOTA_AERONAVE"].ToString()));
                            o_TGENM_PERMISO_VUELO_AUT.FLG_AUT_FLOTA_PERSONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AUT_FLOTA_AERONAVE"].ToString()));

                            //DATOS DEL AMBITO DEL PERMISO
                            T_GENM_PERMISO_AMBITO_AUT o_T_GENM_PERMISO_AMBITO_AUT = new T_GENM_PERMISO_AMBITO_AUT();
                            o_T_GENM_PERMISO_AMBITO_AUT.XID_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_TIPO_AMBITO"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_PERMISO_AMBITO_AUT.ID_TIPO_AMBITO = Convert.ToInt32(dr["ID_TIPO_AMBITO"].ToString());
                            o_T_GENM_PERMISO_AMBITO_AUT.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                            o_T_GENM_PERMISO_AMBITO_AUT.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_PERMISO_AMBITO_AUT.DESC_TIPO_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                            o_T_GENM_PERMISO_AMBITO_AUT.DESC_ACTIVIDAD = dr["DESC_ACTIVIDAD"].ToString();
                            o_T_GENM_PERMISO_AMBITO_AUT.FLG_GPS = Convert.ToBoolean(Convert.ToInt16(dr["FLG_GPS"].ToString()));

                            o_TGENM_PERMISO_VUELO_AUT.o_GENM_PERMISO_AMBITO_AUT = o_T_GENM_PERMISO_AMBITO_AUT;

                        }


                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {
                            //DATOS DEL SOLICITANTE
                            T_GENM_SOLICITANTE_PERMISO_AUT o_GENM_SOLICITANTE_PERMISO_AUT = new T_GENM_SOLICITANTE_PERMISO_AUT();
                            o_GENM_SOLICITANTE_PERMISO_AUT.XID_SOLICITANTE = CShrapEncryption.EncryptString(dr1["ID_SOLICTANTE_AUT"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_PERMISO_AUT.XID_HPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr1["ID_HPERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_PERMISO_AUT.RAZON_SOCIAL = dr1["RAZON_SOCIAL"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.XID_PAIS = CShrapEncryption.EncryptString(dr1["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_PERMISO_AUT.DESC_PAIS = dr1["DESC_PAIS"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.DIRECCION = dr1["DIRECCION"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.NOMBRE_REPRESENTANTE = dr1["NOMBRE_REPRESENTANTE"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.APELLIDO_REPRESENTANTE = dr1["APELLIDO_REPRESENTANTE"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr1["TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_PERMISO_AUT.DESC_TDOCUMENTO = dr1["DESC_TDOCUMENTO"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.NUM_DOCUMENTO = dr1["NUM_DOCUMENTO"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.CORREO = dr1["CORREO"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.XID_PAIS_TELEFONO = CShrapEncryption.EncryptString(dr1["ID_PAIS_TELEFONO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_PERMISO_AUT.DESC_PAIS_TELEFONO = dr1["DESC_PAIS_TEL"].ToString();
                            o_GENM_SOLICITANTE_PERMISO_AUT.NUM_TELEFONO = dr1["NUM_TELEFONO"].ToString();

                            o_GENM_SOLICITANTE_PERMISO_AUT.CORREO_OPERADOR = DataUtil.NullString(dr1["CORREO_OPERADOR"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.NUM_TELEFONO_OPERADOR = DataUtil.NullString(dr1["NUM_TELEFONO_OPERADOR"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.DIRECCION_REPRESENTANTE = DataUtil.NullString(dr1["DIRECCION_REPRESENTANTE"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.CARGO_REPRESENTANTE = DataUtil.NullString(dr1["CARGO_REPRESENTANTE"].ToString());

                            o_GENM_SOLICITANTE_PERMISO_AUT.NOMBRE_FACTURA = DataUtil.NullString(dr1["NOMBRE_FACTURA"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.DIRECCION_FACTURA = DataUtil.NullString(dr1["DIRECCION_FACTURA"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.CORREO_FACTURA = DataUtil.NullString(dr1["CORREO_FACTURA"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.NUM_TELEFONO_FACTURA = DataUtil.NullString(dr1["NUM_TELEFONO_FACTURA"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.XID_PJ_HANDLING = DataUtil.NullString(dr1["RAZON_SOCIAL"].ToString());

                            o_GENM_SOLICITANTE_PERMISO_AUT.RUC_FBO = DataUtil.NullString(dr1["RUC_HANDLING"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.NOMBRE_FBO = DataUtil.NullString(dr1["NOMBRE_HANDLING"].ToString());
                            o_GENM_SOLICITANTE_PERMISO_AUT.DIRECCION_FBO = DataUtil.NullString(dr1["DIRECCION_HANDLING"].ToString());

                            o_GENM_SOLICITANTE_PERMISO_AUT.ID_PERFIL_USUARIO_PV = DataUtil.ObjectToInt32(dr1["ID_PERFIL_USUARIO_PV"]).ToString();


                            o_TGENM_PERMISO_VUELO_AUT.o_GENM_SOLICITANTE_PERMISO_AUT = o_GENM_SOLICITANTE_PERMISO_AUT;
                        }


                        List<T_GEND_PERMISO_OPERACION_AUT> l_T_GEND_PERMISO_OPERACION_AUT = new List<T_GEND_PERMISO_OPERACION_AUT>();
                        List<T_GEND_PERMISO_OPERACION_AUT> l_T_GEND_PERMISO_OPERACION_BASE_AUT = new List<T_GEND_PERMISO_OPERACION_AUT>();

                        foreach (DataRow dr2 in ds.Tables[2].Rows)
                        {
                            if (!Convert.ToBoolean(Convert.ToInt16(dr2["FLG_BASE_OPERACION"].ToString())))
                            {
                                T_GEND_PERMISO_OPERACION_AUT o_GEND_PERMISO_OPERACION_AUT = new T_GEND_PERMISO_OPERACION_AUT();
                                o_GEND_PERMISO_OPERACION_AUT.XID_PERMISO_OPERACION = CShrapEncryption.EncryptString(dr2["ID_PERMISO_OPERACION"].ToString(), VariablesWeb.AuthKey);

                                o_GEND_PERMISO_OPERACION_AUT.ID_DEPARTAMENTO = dr2["ID_DEPARTAMENTO_OPERACION"].ToString();
                                o_GEND_PERMISO_OPERACION_AUT.DESC_DEPARTAMENTO = DataUtil.TitleCaseString(dr2["DESC_DEPARTAMENTO_OPERACION"].ToString());

                                o_GEND_PERMISO_OPERACION_AUT.ID_PROVINCIA = dr2["ID_PROVINCIA_OPERACION"].ToString();
                                o_GEND_PERMISO_OPERACION_AUT.DESC_PROVINCIA = dr2["DESC_PROVINCIA_OPERACION"].ToString();

                                o_GEND_PERMISO_OPERACION_AUT.ID_DISTRITO = dr2["ID_DISTRITO_OPERACION"].ToString();
                                o_GEND_PERMISO_OPERACION_AUT.DESC_DISTRITO = dr2["DESC_DISTRITO_OPERACION"].ToString();

                                o_GEND_PERMISO_OPERACION_AUT.ID_TIPO_AERODROMO = Convert.ToInt32(dr2["ID_TIPO_AERODROMO"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.ID_AERODROMO = Convert.ToInt32(dr2["ID_AERODROMO"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.DESC_AERODROMO = dr2["DESC_AERODROMO"].ToString();

                                o_GEND_PERMISO_OPERACION_AUT.F_DENOMINACION = DataUtil.NullString(dr2["F_DENOMINACION"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_ELEVACION = DataUtil.NullString(dr2["F_ELEVACION"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LAT_ORIENTACION = DataUtil.NullString(dr2["F_LAT_ORIENTACION"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LAT_GRADO = DataUtil.NullString(dr2["F_LAT_GRADO"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LAT_MIN = DataUtil.NullString(dr2["F_LAT_MIN"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LAT_SEG = DataUtil.NullString(dr2["F_LAT_SEG"].ToString());

                                o_GEND_PERMISO_OPERACION_AUT.F_LONG_ORIENTACION = DataUtil.NullString(dr2["F_LONG_ORIENTACION"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LONG_GRADO = DataUtil.NullString(dr2["F_LONG_GRADO"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LONG_MIN = DataUtil.NullString(dr2["F_LONG_MIN"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_LONG_SEG = DataUtil.NullString(dr2["F_LONG_SEG"].ToString());

                                o_GEND_PERMISO_OPERACION_AUT.F_DIM_LARGO = DataUtil.NullString(dr2["F_DIM_LARGO"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_DIM_ANCHO = DataUtil.NullString(dr2["F_DIM_ANCHO"].ToString());

                                o_GEND_PERMISO_OPERACION_AUT.F_ORIENTACION_MAG_1 = DataUtil.NullString(dr2["F_ORIENTACION_MAG_1"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.F_ORIENTACION_MAG_2 = DataUtil.NullString(dr2["F_ORIENTACION_MAG_2"].ToString());

                                //o_GEND_PERMISO_OPERACION_AUT.ID_SUPERFICIE_AUT = Convert.ToInt32(dr2["ID_SUPERFICIE_AUT"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.DESC_SUPERFICIE = DataUtil.TitleCaseString(DataUtil.NullString(dr2["DESC_SUPERFICIE"].ToString()));

                                o_GEND_PERMISO_OPERACION_AUT.DESC_OBSTRUCCION = DataUtil.NullString(dr2["DESC_OBSTRUCCION"].ToString());
                                o_GEND_PERMISO_OPERACION_AUT.DESC_MATRICULAS = DataUtil.NullString(dr2["DESC_MATRICULAS"].ToString());

                                l_T_GEND_PERMISO_OPERACION_AUT.Add(o_GEND_PERMISO_OPERACION_AUT);
                            }
                            else
                            {
                                T_GEND_PERMISO_OPERACION_AUT o_GEND_PERMISO_OPERACION_BASE_AUT = new T_GEND_PERMISO_OPERACION_AUT();

                                o_GEND_PERMISO_OPERACION_BASE_AUT.XID_PERMISO_OPERACION = CShrapEncryption.EncryptString(dr2["ID_PERMISO_OPERACION"].ToString(), VariablesWeb.AuthKey);

                                o_GEND_PERMISO_OPERACION_BASE_AUT.ID_DEPARTAMENTO = dr2["ID_DEPARTAMENTO_OPERACION"].ToString();
                                o_GEND_PERMISO_OPERACION_BASE_AUT.DESC_DEPARTAMENTO = " - " + DataUtil.TitleCaseString(dr2["DESC_DEPARTAMENTO_OPERACION"].ToString());

                                o_GEND_PERMISO_OPERACION_BASE_AUT.ID_TIPO_AERODROMO = Convert.ToInt32(dr2["ID_TIPO_AERODROMO"].ToString());
                                o_GEND_PERMISO_OPERACION_BASE_AUT.ID_AERODROMO = Convert.ToInt32(dr2["ID_AERODROMO"].ToString());
                                o_GEND_PERMISO_OPERACION_BASE_AUT.DESC_AERODROMO = DataUtil.TitleCaseString(dr2["DESC_AERODROMO"].ToString());

                                l_T_GEND_PERMISO_OPERACION_BASE_AUT.Add(o_GEND_PERMISO_OPERACION_BASE_AUT);
                            }

                        }

                        List<T_MAE_MATERIAL_AERONAUTICO_AUT> l_MAE_MATERIAL_AERONAUTICO_AUT = new List<T_MAE_MATERIAL_AERONAUTICO_AUT>();
                        foreach (DataRow dr3 in ds.Tables[3].Rows)
                        {
                            T_MAE_MATERIAL_AERONAUTICO_AUT o_MAE_MATERIAL_AERONAUTICO_AUT = new T_MAE_MATERIAL_AERONAUTICO_AUT();
                            o_MAE_MATERIAL_AERONAUTICO_AUT.XID_MATERIAL_AERONAUTICO = CShrapEncryption.EncryptString(dr3["ID_MATERIAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                            o_MAE_MATERIAL_AERONAUTICO_AUT.ID_AERONAVE_PA = Convert.ToInt32(dr3["ID_AERONAVE_PA"].ToString());
                            o_MAE_MATERIAL_AERONAUTICO_AUT.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr3["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_MAE_MATERIAL_AERONAUTICO_AUT.MATRICULA = dr3["MATRICULA"].ToString();
                            o_MAE_MATERIAL_AERONAUTICO_AUT.DESC_FABRICANTE = dr3["DESC_FABRICANTE"].ToString();
                            o_MAE_MATERIAL_AERONAUTICO_AUT.DESC_MODELO = dr3["DESC_MODELO"].ToString();
                            o_MAE_MATERIAL_AERONAUTICO_AUT.PESO_VACIO = Convert.ToDecimal(dr3["PESO_VACIO"].ToString()).ToString("n2");

                            o_MAE_MATERIAL_AERONAUTICO_AUT.CALL_SIGN = DataUtil.NullString(dr3["CALL_SIGN"]);
                            o_MAE_MATERIAL_AERONAUTICO_AUT.TCAS = DataUtil.NullString(dr3["T_CAS"]);
                            o_MAE_MATERIAL_AERONAUTICO_AUT.NIVEL_RUIDO_3 = DataUtil.NullString(dr3["NIVEL_RUIDO_3"]);

                            l_MAE_MATERIAL_AERONAUTICO_AUT.Add(o_MAE_MATERIAL_AERONAUTICO_AUT);
                        }

                        List<T_GEND_PERSONAL_PERMISO_AUT> l_GEND_PERSONAL_PERMISO_AUT = new List<T_GEND_PERSONAL_PERMISO_AUT>();
                        foreach (DataRow dr4 in ds.Tables[4].Rows)
                        {
                            T_GEND_PERSONAL_PERMISO_AUT o_GEND_PERSONAL_PERMISO_AUT = new T_GEND_PERSONAL_PERMISO_AUT();
                            o_GEND_PERSONAL_PERMISO_AUT.XID_PERSONAL_AEREO = CShrapEncryption.EncryptString(dr4["ID_PERSONAL_AEREO"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PERSONAL_PERMISO_AUT.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr4["ID_PERSONAL_AERONAUTICO"].ToString());
                            o_GEND_PERSONAL_PERMISO_AUT.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr4["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_PERSONAL_PERMISO_AUT.NOMBRE_PERSONAL = dr4["NOMBRE_PERSONAL"].ToString();
                            o_GEND_PERSONAL_PERMISO_AUT.APELLIDO_PERSONAL = dr4["APELLIDO_PERSONAL"].ToString();
                            o_GEND_PERSONAL_PERMISO_AUT.NOMBRE_COMPLETO = dr4["NOMBRE_PERSONAL"].ToString() + " " + dr4["APELLIDO_PERSONAL"].ToString();
                            o_GEND_PERSONAL_PERMISO_AUT.DESC_TIPO_FUNCION = DataUtil.TitleCaseString(dr4["DESC_FUNCION"].ToString());
                            o_GEND_PERSONAL_PERMISO_AUT.DESC_NACIONALIDAD = DataUtil.TitleCaseString(dr4["DESC_NACIONALIDAD"].ToString());
                            o_GEND_PERSONAL_PERMISO_AUT.XID_LICENCIA = CShrapEncryption.EncryptString(dr4["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);

                            string _FOTO = ConfigurationManager.AppSettings["no_foto"];

                            o_GEND_PERSONAL_PERMISO_AUT.ARCHIVO_FOTO = DataUtil.NullString(dr4["ARCHIVO_FOTO"]).Trim().Length == 0 ? _FOTO : dr4["ARCHIVO_FOTO"].ToString();

                            l_GEND_PERSONAL_PERMISO_AUT.Add(o_GEND_PERSONAL_PERMISO_AUT);
                        }
                        /*LISTADO DE ARCHIVOS*/

                        //LISTADO DE LOS TIPOS DE ADJUNTO (SOLO LOS ADJUNTADOS)
                        List<T_MAE_TIPO_ADJUNTO_AUT> l_MAE_TIPO_ADJUNTO_AUT = new List<T_MAE_TIPO_ADJUNTO_AUT>();
                        foreach (DataRow dr5 in ds.Tables[5].Rows)
                        {
                            T_MAE_TIPO_ADJUNTO_AUT o_MAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT();
                            o_MAE_TIPO_ADJUNTO_AUT.XID_TIPO_ADJUNTO_AUT = CShrapEncryption.EncryptString(dr5["ID_TIPO_ADJUNTO_AUT"].ToString(), VariablesWeb.AuthKey);
                            o_MAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_ESP = DataUtil.NullString(dr5["DESC_ADJUNTO_ESP"]);
                            o_MAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_ENG = DataUtil.NullString(dr5["DESC_ADJUNTO_ENG"]);
                            o_MAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_FULL = o_MAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_ESP + " / " + o_MAE_TIPO_ADJUNTO_AUT.DESC_ADJUNTO_ENG;
                            l_MAE_TIPO_ADJUNTO_AUT.Add(o_MAE_TIPO_ADJUNTO_AUT);
                        }

                        //LISTADO LOS DOCUMENTOS ADJUNTADOS
                        List<T_GEND_FILE_PERMISO_AUT> l_GEND_FILE_PERMISO_AUT = new List<T_GEND_FILE_PERMISO_AUT>();
                        foreach (DataRow dr6 in ds.Tables[6].Rows)
                        {
                            T_GEND_FILE_PERMISO_AUT o_GEND_FILE_PERMISO_AUT = new T_GEND_FILE_PERMISO_AUT();
                            o_GEND_FILE_PERMISO_AUT.XID_FILE_PERMISO_AUT = CShrapEncryption.EncryptString(dr6["ID_FILE_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_FILE_PERMISO_AUT.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr6["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_FILE_PERMISO_AUT.XID_TIPO_ADJUNTO_AUT = CShrapEncryption.EncryptString(dr6["ID_TIPO_ADJUNTO_AUT"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_FILE_PERMISO_AUT.NOMBRE_ARCHIVO = dr6["NOMBRE_ARCHIVO"].ToString();
                            o_GEND_FILE_PERMISO_AUT.DESC_FILE = dr6["DESC_FILE"].ToString();
                            l_GEND_FILE_PERMISO_AUT.Add(o_GEND_FILE_PERMISO_AUT);
                        }


                        T_GENM_CONCEPTO_TUPA o_GENM_CONCEPTO_TUPA = null;

                        foreach (DataRow dr7 in ds.Tables[7].Rows)
                        {
                            o_GENM_CONCEPTO_TUPA = new T_GENM_CONCEPTO_TUPA();
                            o_GENM_CONCEPTO_TUPA.ID_CONCEPTO_TUPA = Convert.ToInt32(dr7["ID_CONCEPTO_TUPA"].ToString());
                            o_GENM_CONCEPTO_TUPA.DESCRIPCION = dr7["DESCRIPCION"].ToString();
                            o_GENM_CONCEPTO_TUPA.CODIGO_TUPA = dr7["CODIGO_TUPA"].ToString();
                            o_GENM_CONCEPTO_TUPA.CODIGO_TRIBUTO = dr7["CODIGO_TRIBUTO"].ToString();
                            o_GENM_CONCEPTO_TUPA.UIT = Convert.ToDecimal(dr7["UIT"].ToString());
                        }

                        //RUTA DEL PERMISO
                        List<T_GEND_RUTA_AERODROMO_AUT> l_GEND_RUTA_AERODROMO_AUT = new List<T_GEND_RUTA_AERODROMO_AUT>();
                        foreach (DataRow dr8 in ds.Tables[8].Rows)
                        {
                            T_GEND_RUTA_AERODROMO_AUT o_GEND_RUTA_AERODROMO_AUT = new T_GEND_RUTA_AERODROMO_AUT();
                            o_GEND_RUTA_AERODROMO_AUT.NRO_REGISTRO = DataUtil.ObjectToInt32(dr8["ITEM"]);
                            o_GEND_RUTA_AERODROMO_AUT.DESC_RUTA = DataUtil.NullString(dr8["DESC_RUTA"]);
                            o_GEND_RUTA_AERODROMO_AUT.ALTERNO_DESC_RUTA = DataUtil.NullString(dr8["ALTERNO_DESC_RUTA"]);
                            /*o_GEND_RUTA_AERODROMO_AUT.ORDEN =  DataUtil.ObjectToInt32(dr8["ORDEN"]);*/
                            //AEDROMO DE ORIGEN

                            o_GEND_RUTA_AERODROMO_AUT.XID_ID_AERODROMO_ORIGEN = CShrapEncryption.EncryptString(dr8["ID_AERODROMO_ORIGEN"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_RUTA_AERODROMO_AUT.OACI_ORIGEN = DataUtil.NullString(dr8["OACI_ORIGEN"]);
                            o_GEND_RUTA_AERODROMO_AUT.DESC_AERODROMO_ORIGEN = DataUtil.NullString(dr8["DESC_AERODROMO_ORIGEN"]);

                            //AERODROMO DE DESTINO
                            o_GEND_RUTA_AERODROMO_AUT.XID_ID_AERODROMO_DESTINO = CShrapEncryption.EncryptString(dr8["ID_AERODROMO_DESTINO"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_RUTA_AERODROMO_AUT.OACI_DESTINO = DataUtil.NullString(dr8["OACI_DESTINO"]);
                            o_GEND_RUTA_AERODROMO_AUT.DESC_AERODROMO_DESTINO = DataUtil.NullString(dr8["DESC_AERODROMO_DESTINO"]);

                            o_GEND_RUTA_AERODROMO_AUT.XFECHA_ARRIBO = DataUtil.NullString(dr8["XFECHA_ARRIBO"]);
                            o_GEND_RUTA_AERODROMO_AUT.XFECHA_DESPEGUE = DataUtil.NullString(dr8["XFECHA_DESPEGUE"]);

                            o_GEND_RUTA_AERODROMO_AUT.XF_LUN = DataUtil.ObjectToInt32(dr8["F_LUN"]) > 0 ? "1" : " ";
                            o_GEND_RUTA_AERODROMO_AUT.XF_MAR = DataUtil.ObjectToInt32(dr8["F_MAR"]) > 0 ? "2" : " ";
                            o_GEND_RUTA_AERODROMO_AUT.XF_MIE = DataUtil.ObjectToInt32(dr8["F_MIE"]) > 0 ? "3" : " ";
                            o_GEND_RUTA_AERODROMO_AUT.XF_JUE = DataUtil.ObjectToInt32(dr8["F_JUE"]) > 0 ? "4" : " ";
                            o_GEND_RUTA_AERODROMO_AUT.XF_VIE = DataUtil.ObjectToInt32(dr8["F_VIE"]) > 0 ? "5" : " ";
                            o_GEND_RUTA_AERODROMO_AUT.XF_SAB = DataUtil.ObjectToInt32(dr8["F_SAB"]) > 0 ? "6" : " ";
                            o_GEND_RUTA_AERODROMO_AUT.XF_DOM = DataUtil.ObjectToInt32(dr8["F_DOM"]) > 0 ? "7" : " ";

                            int _cant_frecuencia = DataUtil.ObjectToInt32(dr8["F_LUN"]) +
                                                   DataUtil.ObjectToInt32(dr8["F_MAR"]) +
                                                   DataUtil.ObjectToInt32(dr8["F_MIE"]) +
                                                   DataUtil.ObjectToInt32(dr8["F_JUE"]) +
                                                   DataUtil.ObjectToInt32(dr8["F_VIE"]) +
                                                   DataUtil.ObjectToInt32(dr8["F_SAB"]) +
                                                   DataUtil.ObjectToInt32(dr8["F_DOM"]);

                            o_GEND_RUTA_AERODROMO_AUT.XFRECUENCIA = _cant_frecuencia > 0 ? o_GEND_RUTA_AERODROMO_AUT.XF_LUN + o_GEND_RUTA_AERODROMO_AUT.XF_MAR + o_GEND_RUTA_AERODROMO_AUT.XF_MIE + o_GEND_RUTA_AERODROMO_AUT.XF_JUE + o_GEND_RUTA_AERODROMO_AUT.XF_VIE + o_GEND_RUTA_AERODROMO_AUT.XF_SAB + o_GEND_RUTA_AERODROMO_AUT.XF_DOM : " ";
                            o_GEND_RUTA_AERODROMO_AUT.NRO_VUELO = DataUtil.NullString(dr8["NRO_VUELO"]);

                            l_GEND_RUTA_AERODROMO_AUT.Add(o_GEND_RUTA_AERODROMO_AUT);
                        }

                        //OPERADOR Y FACTURA DEL PERMISO

                        T_GENM_OPERADOR_PERMISO_AUT o_T_GENM_OPERADOR_PERMISO_AUT = new T_GENM_OPERADOR_PERMISO_AUT();

                        foreach (DataRow dr9 in ds.Tables[9].Rows)
                        {
                            o_T_GENM_OPERADOR_PERMISO_AUT = new T_GENM_OPERADOR_PERMISO_AUT();
                            o_T_GENM_OPERADOR_PERMISO_AUT.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr9["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_OPERADOR_PERMISO_AUT.XCONT_PERMISO = CShrapEncryption.EncryptString(dr9["CONT_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_OPERADOR_PERMISO_AUT.XID_OPERADOR_PERMISO_AUT = CShrapEncryption.EncryptString(dr9["ID_OPERADOR_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_OPERADOR_PERMISO_AUT.XID_HPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr9["ID_HPERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_OPERADOR_PERMISO_AUT.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr9["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_OPERADOR_PERMISO_AUT.RUC = DataUtil.NullString(dr9["RUC"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.RAZON_SOCIAL_OPERADOR = DataUtil.NullString(dr9["RAZON_SOCIAL_OPERADOR"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.DIRECCION_OPERADOR = DataUtil.NullString(dr9["DIRECCION_OPERADOR"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.DESC_PAIS_OPERADOR = DataUtil.NullString(dr9["DESC_PAIS"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.NUM_TELEFONO_OPERADOR = DataUtil.NullString(dr9["NUM_TELEFONO_OPERADOR"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.CORREO_OPERADOR = DataUtil.NullString(dr9["CORREO_OPERADOR"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.RAZON_SOCIAL_FACTURA = DataUtil.NullString(dr9["RAZON_SOCIAL_FACTURA"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.DIRECCION_FACTURA = DataUtil.NullString(dr9["DIRECCION_FACTURA"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.CORREO_FACTURA = DataUtil.NullString(dr9["CORREO_FACTURA"].ToString());
                            o_T_GENM_OPERADOR_PERMISO_AUT.NUM_TELEFONO_FACTURA = DataUtil.NullString(dr9["NUM_TELEFONO_FACTURA"].ToString());

                        }


                        o_TGENM_PERMISO_VUELO_AUT.l_GEND_PERMISO_OPERACION_AUT = l_T_GEND_PERMISO_OPERACION_AUT;
                        o_TGENM_PERMISO_VUELO_AUT.l_GEND_PERMISO_OPERACION_BASE_AUT = l_T_GEND_PERMISO_OPERACION_BASE_AUT;
                        o_TGENM_PERMISO_VUELO_AUT.l_MAE_MATERIAL_AERONAUTICO_AUT = l_MAE_MATERIAL_AERONAUTICO_AUT;
                        o_TGENM_PERMISO_VUELO_AUT.l_GEND_PERSONAL_PERMISO_AUT = l_GEND_PERSONAL_PERMISO_AUT;

                        /*ADJUNTOS ASOCIADOS*/
                        o_TGENM_PERMISO_VUELO_AUT.l_MAE_TIPO_ADJUNTO_AUT = l_MAE_TIPO_ADJUNTO_AUT;
                        o_TGENM_PERMISO_VUELO_AUT.l_GEND_FILE_PERMISO_AUT = l_GEND_FILE_PERMISO_AUT;

                        o_TGENM_PERMISO_VUELO_AUT.l_GEND_RUTA_AERODROMO_AUT = l_GEND_RUTA_AERODROMO_AUT;

                        o_TGENM_PERMISO_VUELO_AUT.o_GENM_CONCEPTO_TUPA = o_GENM_CONCEPTO_TUPA;
                        o_TGENM_PERMISO_VUELO_AUT.o_T_GENM_OPERADOR_PERMISO_AUT = o_T_GENM_OPERADOR_PERMISO_AUT;
                    }
                    else
                    {
                        o_TGENM_PERMISO_VUELO_AUT = null;
                    }

                    return o_TGENM_PERMISO_VUELO_AUT;
                }
            }
        }


        public BETramitePVN PRD_SELECT_TRAMITE_PVN(BETramitePVN o_GENM_PERMISO_VUELO_AUT)
             {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SELECT_TRAMITE_PVN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Permiso_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    BETramitePVN o_BETramitePVN = null ;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_BETramitePVN.RUC = dr["RUC"].ToString();
                        o_BETramitePVN.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FEC_TRAMITE"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = DataUtil.NullString(dr["STR_EXPEDIENTE_TUPA"]);
                        o_BETramitePVN.ID_TIPO_AMBITO = DataUtil.ObjectToInt32(dr["ID_TIPO_AMBITO"]);
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["DESC_ACTIVIDAD"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.XID_PASO_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_PASO_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        //OBTENEMOS EL MAXIMO PERMISO DE VUELO
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = DataUtil.NullStringUpper(dr["DESC_SITUACION"].ToString());

                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    return o_BETramitePVN;

                }
            }
        }

        /// <summary>
        /// SELECT SOLICITUD DE PERMISO DE VUELO
        /// </summary>
        /// <param name="obj_BETramitePVN"></param>
        /// <returns></returns>
        public BETramitePVN PRD_SELECT_SOLICITUD_PV(BETramitePVN obj_BETramitePVN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SELECT_SOLICITUD_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cont_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_BETramitePVN.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Permiso_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    BETramitePVN o_BETramitePVN = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_BETramitePVN.RUC = dr["RUC"].ToString();
                        o_BETramitePVN.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        o_BETramitePVN.ID_TIPO_AMBITO = DataUtil.ObjectToInt32(dr["ID_TIPO_AMBITO"]);
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["DESC_ACTIVIDAD"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.XID_PASO_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_PASO_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        //OBTENEMOS EL MAXIMO PERMISO DE VUELO
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = DataUtil.NullStringUpper(dr["DESC_SITUACION"].ToString());

                        //o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    return o_BETramitePVN;

                }
            }
        }

        public BETramitePVN PRD_MSELECT_PASO_TRAMITE_PVN(BETramitePVN o_GENM_PERMISO_VUELO_AUT, string XID_PASO_PERMISO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_PASO_TRAMITE_PVN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Paso_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PASO_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Paso_Permiso_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    BETramitePVN o_BETramitePVN = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_BETramitePVN.RUC = dr["RUC"].ToString();
                        o_BETramitePVN.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FEC_TRAMITE"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["STR_EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.ID_TIPO_AMBITO = DataUtil.ObjectToInt32(dr["ID_TIPO_AMBITO"]);
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["DESC_ACTIVIDAD"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        o_BETramitePVN.STR_FECHA_DERIVA = DataUtil.NullString(dr["FECHA_DERIVA"]);
                        o_BETramitePVN.STR_OBS_DERIVA = DataUtil.NullString(dr["OBS_DERIVA"]);
                    }

                    return o_BETramitePVN;

                }
            }
        }

        public List<BETramitePVN> prd_pag_bandeja_colaboradorPVN(int ID_USUARIO, string RAZON_SOCIAL, int page = 0, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_BANDEJA_COLABORADOR", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = RAZON_SOCIAL.ToUpper().Trim();
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_DERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_DERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_BETramitePVN.RUC = dr["RUC"].ToString();
                        o_BETramitePVN.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FEC_TRAMITE"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["STR_EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.ID_TIPO_AMBITO = DataUtil.ObjectToInt32(dr["ID_TIPO_AMBITO"].ToString());
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["DESC_ACTIVIDAD"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }


        public List<T_GENM_PASO_PERMISO_AUT> PRD_PAG_ACCIONES_SOLICITUD_AUT(string XID_PERMISO_VUELO_AUT, string CONT_PERMISO, int page = 0, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_PAG_ACCIONES_SOLICITUD_AUT", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Vuelo_Aut", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERMISO_VUELO_AUT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cont_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(CONT_PERMISO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Cur_Acciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PASO_PERMISO_AUT> l_GENM_PASO_PERMISO_AUT = new List<T_GENM_PASO_PERMISO_AUT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT = new T_GENM_PASO_PERMISO_AUT();
                        o_GENM_PASO_PERMISO_AUT.XID_PASO_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_PASO_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PASO_PERMISO_AUT.X_PASO = DataUtil.NullString(dr["PASO"]);
                        o_GENM_PASO_PERMISO_AUT.COLOR_PASO = DataUtil.NullString(dr["COLOR"]);
                        o_GENM_PASO_PERMISO_AUT.DESC_PASO = DataUtil.NullString(dr["DESCRIPCION"].ToString());
                        o_GENM_PASO_PERMISO_AUT.LOGIN = DataUtil.NullString(dr["LOGIN"].ToString());
                        o_GENM_PASO_PERMISO_AUT.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);
                        o_GENM_PASO_PERMISO_AUT.STR_FEC_REG = o_GENM_PASO_PERMISO_AUT.FEC_REG.ToString("ddMMyyyyHHmmss");
                        o_GENM_PASO_PERMISO_AUT.OBS_PASO = DataUtil.NullString(dr["OBS_PASO"].ToString());
                        o_GENM_PASO_PERMISO_AUT.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString()));
                        o_GENM_PASO_PERMISO_AUT.XCONT_PERMISO = DataUtil.NullString(CONT_PERMISO);
                        o_GENM_PASO_PERMISO_AUT.FLG_APROBADO = false;
                        if (DataUtil.ObjectToInt32(dr["ID_PV_SITUACION_PERMISO"]) == (int)EnumSituacionPermiso.APROBADO)
                        {
                            o_GENM_PASO_PERMISO_AUT.FLG_APROBADO = true;
                        }
                        o_GENM_PASO_PERMISO_AUT.XID_SITUACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);

                        o_GENM_PASO_PERMISO_AUT.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());

                        l_GENM_PASO_PERMISO_AUT.Add(o_GENM_PASO_PERMISO_AUT);
                    }

                    return l_GENM_PASO_PERMISO_AUT;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_DET_PASO_OBS(T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT, XElement xEleObservacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_DET_PASO_OBS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PASO_PERMISO_AUT.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Paso_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_PASO_PERMISO_AUT.XID_PASO_PERMISO_AUT).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PASO_PERMISO_AUT.XID_PASO_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Observacion", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.NullString(xEleObservacion);
                    cmd.Parameters.Add("In_Id_Situacion_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PASO_PERMISO_AUT.XID_SITUACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PASO_PERMISO_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PASO_PERMISO_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PASO_PERMISO_AUT.FEC_REG;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /// <summary>
        /// PAGINA LOS CORREO DEL SOLICITANTE DE PERMISO DE VUELO
        /// </summary>
        /// <param name="XID_PERMISO_VUELO"></param>
        /// <returns></returns>
        public List<T_GENM_SOLICITANTE_PERMISO_AUT> PRD_PAG_EMAIL_SOLICITANTE_AUT(string XID_PERMISO_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_PAG_EMAIL_SOLICITANTE_AUT", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERMISO_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Email", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SOLICITANTE_PERMISO_AUT> l_GENM_SOLICITANTE_PERMISO_AUT = new List<T_GENM_SOLICITANTE_PERMISO_AUT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if(DataUtil.NullString(dr["CORREO"]).Length>0)
                        {
                            T_GENM_SOLICITANTE_PERMISO_AUT o_GENM_SOLICITANTE_PERMISO_AUT = new T_GENM_SOLICITANTE_PERMISO_AUT();
                            o_GENM_SOLICITANTE_PERMISO_AUT.CORREO = DataUtil.NullString(dr["CORREO"]);
                            l_GENM_SOLICITANTE_PERMISO_AUT.Add(o_GENM_SOLICITANTE_PERMISO_AUT);
                        }
                    }

                    return l_GENM_SOLICITANTE_PERMISO_AUT;
                }
            }
        }

        public Dictionary<string, object> PRD_ARCHIVE_PV (T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT)
        {
             using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_ARCHIVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_ContPermiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XCONT_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Archive", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PERMISO_VUELO_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERMISO_VUELO_AUT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PERMISO_VUELO_AUT.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }
    }
}
