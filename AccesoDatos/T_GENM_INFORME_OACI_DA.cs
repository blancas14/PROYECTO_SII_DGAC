using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_INFORME_OACI_DA : BaseConexion
    {
        public T_GENM_INFORME_OACI prd_get_informe_oaci(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_get_informe_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.XID_INFORME_OACI.Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Informe.XID_INFORME_OACI.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.XID_TRABAJADOR.Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Informe.XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Informe", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();
                    o_Oaci.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                    o_Oaci.o_T_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                    o_Oaci.l_T_GENM_ARCHIVO_OACI = new List<T_GENM_ARCHIVO_OACI>();

                    o_Oaci.FLG_INFORME = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mes.Add(o_Mes);
                    }
                    o_Oaci.l_T_MAE_MES = l_Mes;

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Oaci.o_T_GENM_COORDINACION_TECNICA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION"]);
                        o_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Oaci.o_T_GENM_COORDINACION_TECNICA.DESCRIPCIONDIRMTC = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);

                    }


                    o_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString((VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL).ToString(), VariablesWeb.AuthKey);
                    o_Oaci.o_T_GENM_PERSONA_NATURAL.NOMBRE = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE;
                    o_Oaci.o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO;
                    o_Oaci.o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO;

                    var mes_pa = DateTime.Now.Month.ToString();
                    o_Oaci.ID_MES = Convert.ToInt32(mes_pa);

                    DateTime hoy = DateTime.Now;
                    o_Oaci.DESC_ANIO = hoy.Year.ToString();


                    o_Oaci.FECHA_INFORME_INICIO = new DateTime(hoy.Year, hoy.Month, 1);
                    o_Oaci.FECHA_INFORME_FINAL = DataUtil.ObjectToDateTimeTryParse(o_Oaci.FECHA_INFORME_INICIO).AddMonths(1).AddDays(-1);


                    if (o_Oaci.FLG_INFORME)
                    {
                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            o_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Oaci.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                            o_Oaci.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                            o_Oaci.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                            o_Oaci.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                            o_Oaci.FECHA_INFORME_INICIO = DataUtil.ObjectToDateTimeNull(dr["FECHA_INFORME_INICIO"]);
                            o_Oaci.FECHA_INFORME_FINAL = DataUtil.ObjectToDateTimeNull(dr["FECHA_INFORME_FINAL"]);
                            o_Oaci.ID_INFORME_OACI = DataUtil.ObjectToIntTryParse(dr["ID_INFORME_OACI"]);
                            o_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                            o_Oaci.o_T_GENM_PERSONA_NATURAL.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                            o_Oaci.o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                            o_Oaci.o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                            o_Oaci.o_T_GENM_COORDINACION_TECNICA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                            o_Oaci.o_T_GENM_COORDINACION_TECNICA.DESCRIPCIONDIRMTC = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        }

                        List<T_GENM_ARCHIVO_OACI> l_Archivo = new List<T_GENM_ARCHIVO_OACI>();
                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            T_GENM_ARCHIVO_OACI o_Archivo = new T_GENM_ARCHIVO_OACI();
                            o_Archivo.XID_ARCHIVO_OACI = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Archivo.ID_ARCHIVO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OACI"]);
                            o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + " - " + DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                            o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                            l_Archivo.Add(o_Archivo);
                        }
                        o_Oaci.l_T_GENM_ARCHIVO_OACI = l_Archivo;


                    }

                    cn.Close();

                    return o_Oaci;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_informe(T_GENM_INFORME_OACI o_Informe, XElement xEleActividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_insertar_informe", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Informe", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;

                    cmd.Parameters.Add("In_Xml_Actividad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleActividad.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Informe", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe(int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_pag_informe", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Vuelo = new T_GENM_INFORME_OACI();
                        o_Vuelo.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Vuelo.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Vuelo.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_Informe.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Informe;
                }
            }
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_user(string NOMBRE_COMPLETO, int Id_Persona_Natural, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_pag_informe_user", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Vuelo = new T_GENM_INFORME_OACI();
                        o_Vuelo.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Vuelo.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Vuelo.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Vuelo.LOGIN = dr["LOGIN"].ToString();
                        o_Vuelo.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Vuelo.ID_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OACI"]);
                        o_Vuelo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());

                        DomainUser = ValidDirectory.UserEntry(o_Vuelo.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_Vuelo.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_Vuelo.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_Informe.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Informe;
                }
            }
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_dl_ct(string NOMBRE_COMPLETO, int Id_Persona_Natural, int Id_Direccion, int Id_Coordinacion, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_pag_informe_dl_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Direccion);
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinacion);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Vuelo = new T_GENM_INFORME_OACI();
                        o_Vuelo.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Vuelo.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Vuelo.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Vuelo.LOGIN = dr["LOGIN"].ToString();
                        o_Vuelo.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Vuelo.ID_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OACI"]);
                        o_Vuelo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());

                        DomainUser = ValidDirectory.UserEntry(o_Vuelo.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_Vuelo.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_Vuelo.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_Informe.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Informe;
                }
            }
        }
        public Dictionary<string, object> prd_update_informe(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_update_informe", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Informe*/
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_INFORME_OACI;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Informe.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Informe.FECHA_INFORME_FINAL).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_REG;
                    cmd.Parameters.Add("In_Id_Seguimiento_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;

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
        public T_GENM_INFORME_OACI prd_rpt_informe_oaci(string Id_Informe_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_rpt_informe_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Informe_Oaci, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Oaci.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Oaci.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Oaci.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Oaci.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                    }

                    List<T_GEND_ACTIVIDAD_OACI> l_Actividad = new List<T_GEND_ACTIVIDAD_OACI>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();
                        o_Actividad.XID_ACTIVIDAD_OACI = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Actividad.META = DataUtil.ObjectToStringTryParse(dr["META"]);
                        o_Actividad.ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ACTIVIDAD"]);
                        o_Actividad.ENTREGABLE = DataUtil.ObjectToStringTryParse(dr["ENTREGABLE"]);
                        o_Actividad.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMA_INICIO"]).Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_INICIO"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMA_FINAL"]).Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Actividad.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_Actividad.XFECHA_CUMPLE = DataUtil.NullString(dr["FECHA_CUMPLIDO"]).Trim().Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_CUMPLIDO"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.EVIDENCIA = DataUtil.ObjectToStringTryParse(dr["EVIDENCIA"]);
                        o_Actividad.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Actividad.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_DIFICULTAD_OACI"]);
                        o_Actividad.DESC_DIFICULTAD = DataUtil.ObjectToStringTryParse(dr["DESC_DIFICULTAD"]);
                        o_Actividad.OBS_JEFE = DataUtil.ObjectToStringTryParse(dr["OBS_JEFE"]);
                        o_Actividad.XFECHA_META_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_META_INICIO"]).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.XFECHA_META_FIN = DataUtil.ObjectToDateTime(dr["FECHA_META_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        l_Actividad.Add(o_Actividad);
                    }
                    o_Oaci.l_T_GEND_ACTIVIDAD_OACI = l_Actividad;


                    cn.Close();

                    return o_Oaci;
                }
            }
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_admin(string NOMBRE_COMPLETO, int Id_Persona_Natural, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10, string Id_Direccion = "", string Id_CT = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_pag_informe_admin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Direccion);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Vuelo = new T_GENM_INFORME_OACI();
                        o_Vuelo.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Vuelo.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Vuelo.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Vuelo.LOGIN = dr["LOGIN"].ToString();
                        o_Vuelo.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Vuelo.ID_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OACI"]);
                        o_Vuelo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[8].Value.ToString().Trim());

                        DomainUser = ValidDirectory.UserEntry(o_Vuelo.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_Vuelo.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_Vuelo.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_Informe.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Informe;
                }
            }
        }
        public Dictionary<string, object> prd_habilitar_informe(T_GENM_INFORME_OACI o_Informe)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_habilitar_informe", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Informe.XID_INFORME_OACI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Seguimiento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_SEGUIMIENTO_OACI;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Informe.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Informe.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Informe.FLG_ESTADO).ToString();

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
        public List<T_GENM_TRABAJADOR> prd_lista_personal(string In_Criterio, int Id_Persona)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_personal", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona;
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_PERSONAL = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_TGENM_PERSONAL = new T_GENM_TRABAJADOR();
                        o_TGENM_PERSONAL.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_TGENM_PERSONAL.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_TGENM_PERSONAL.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_TGENM_PERSONAL.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_TGENM_PERSONAL.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.DESC_DIRECCION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION"]);
                        o_TGENM_PERSONAL.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.DESC_COORDINACION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_TGENM_PERSONAL.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);

                        DomainUser = ValidDirectory.UserEntry(o_TGENM_PERSONAL.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_TGENM_PERSONAL.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_TGENM_PERSONAL.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_GENM_PERSONAL.Add(o_TGENM_PERSONAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL;
                }
            }
        }
        public List<T_GENM_INFORME_OACI> prd_pag_informe_dl(string NOMBRE_COMPLETO, int Id_Persona_Natural, string In_CT, int Id_Direccion, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_pag_informe_dl", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Direccion);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_CT);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Vuelo = new T_GENM_INFORME_OACI();
                        o_Vuelo.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Vuelo.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Vuelo.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Vuelo.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Vuelo.LOGIN = dr["LOGIN"].ToString();
                        o_Vuelo.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        //o_Vuelo.ID_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OACI"]);
                        o_Vuelo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());

                        DomainUser = ValidDirectory.UserEntry(o_Vuelo.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_Vuelo.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_Vuelo.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_Informe.Add(o_Vuelo);
                    }

                    cn.Close();
                    return l_Informe;
                }
            }
        }
        public List<T_GENM_INFORME_OACI> prd_rpt_informe_oaci_dl(string NOMBRE_COMPLETO, string Id_Persona_Natural, string Id_Direccion, string Id_CT, string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_rpt_informe_oaci_dl", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Direccion);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cur_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();

                        o_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(dr["ID_INFORME_OACI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION_MTC"]);
                        o_Oaci.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Oaci.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Oaci.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);

                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI = new T_GEND_ACTIVIDAD_OACI();

                        //o_Oaci.o_T_GEND_ACTIVIDAD_OACI.ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.META = DataUtil.ObjectToStringTryParse(dr["META"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ACTIVIDAD"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE = DataUtil.ObjectToStringTryParse(dr["ENTREGABLE"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMA_INICIO"]).Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_INICIO"]).ToString("dd'/'MM'/'yyyy");
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_PROGRAMA_FINAL"]).Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_PROGRAMA_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.XFECHA_CUMPLE = DataUtil.NullString(dr["FECHA_CUMPLIDO"]).Trim().Equals(string.Empty) == true ? "" : DataUtil.ObjectToDateTime(dr["FECHA_CUMPLIDO"]).ToString("dd'/'MM'/'yyyy");
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.EVIDENCIA = DataUtil.ObjectToStringTryParse(dr["EVIDENCIA"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(dr["ID_DIFICULTAD_OACI"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.DESC_DIFICULTAD = DataUtil.ObjectToStringTryParse(dr["DESC_DIFICULTAD"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.OBS_JEFE = DataUtil.ObjectToStringTryParse(dr["OBS_JEFE"]);
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.XFECHA_META_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_META_INICIO"]).ToString("dd'/'MM'/'yyyy");
                        o_Oaci.o_T_GEND_ACTIVIDAD_OACI.XFECHA_META_FIN = DataUtil.ObjectToDateTime(dr["FECHA_META_FINAL"]).ToString("dd'/'MM'/'yyyy");
                        l_Informe.Add(o_Oaci);
                    }

                    cn.Close();

                    return l_Informe;
                }
            }
        }
        public List<T_GENM_TRABAJADOR> prd_search_personal(string In_Criterio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_search_personal", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_PERSONAL = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_TGENM_PERSONAL = new T_GENM_TRABAJADOR();
                        o_TGENM_PERSONAL.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        l_GENM_PERSONAL.Add(o_TGENM_PERSONAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL;
                }
            }
        }
        public T_GENM_TRABAJADOR prd_lista_user_correo(int Id_Persona_Natural, string Id_Anio, int Id_CT, int Id_Direccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_user_correo", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Natural);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Direccion);
                    cmd.Parameters.Add("Out_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Coordinador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Director", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRABAJADOR o_GENM_PERSONAL = new T_GENM_TRABAJADOR();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_GENM_PERSONAL.CORREO_TRABAJADOR = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        o_GENM_PERSONAL.NOMBRES = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                    }

                    cn.Close();
                    return o_GENM_PERSONAL;
                }
            }
        }
        public List<T_GENM_TRABAJADOR> prd_lista_persona_ct(int Id_Persona)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_persona_ct", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona;
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_PERSONAL = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_TGENM_PERSONAL = new T_GENM_TRABAJADOR();
                        o_TGENM_PERSONAL.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_TGENM_PERSONAL.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_TGENM_PERSONAL.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_TGENM_PERSONAL.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_TGENM_PERSONAL.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.DESC_DIRECCION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION"]);
                        o_TGENM_PERSONAL.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.DESC_COORDINACION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_TGENM_PERSONAL.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);

                        DomainUser = ValidDirectory.UserEntry(o_TGENM_PERSONAL.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_TGENM_PERSONAL.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_TGENM_PERSONAL.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_GENM_PERSONAL.Add(o_TGENM_PERSONAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_lista_persona_dl(int Id_Persona)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_persona_dl", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona;
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_PERSONAL = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_TGENM_PERSONAL = new T_GENM_TRABAJADOR();
                        o_TGENM_PERSONAL.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_TGENM_PERSONAL.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_TGENM_PERSONAL.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_TGENM_PERSONAL.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_TGENM_PERSONAL.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.DESC_DIRECCION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION"]);
                        o_TGENM_PERSONAL.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONAL.DESC_COORDINACION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_TGENM_PERSONAL.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);

                        DomainUser = ValidDirectory.UserEntry(o_TGENM_PERSONAL.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_TGENM_PERSONAL.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_TGENM_PERSONAL.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_GENM_PERSONAL.Add(o_TGENM_PERSONAL);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL;
                }
            }
        }

        public T_GENM_INFORME_OACI prd_rpt_informe_admin(string NOMBRE_COMPLETO, string Id_Direccion, string Id_CT, string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_rpt_informe_admin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Direccion);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Informe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_Oaci.l_T_MAE_MES = l_T_Mae_Mes;

                    List<T_GENM_TRABAJADOR> l_Trabajador = new List<T_GENM_TRABAJADOR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_TRABAJADOR o_Trabajador = new T_GENM_TRABAJADOR();
                        o_Trabajador.ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ITEM"]);
                        o_Trabajador.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Trabajador.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToIntTryParse(dr["ID_DIRECCION_MTC_RRHH"]);
                        o_Trabajador.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA_RRHH"]);
                        o_Trabajador.DIRECCION_MTC_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION"]);
                        o_Trabajador.COORDINACION_TECNICA_RRHH = DataUtil.ObjectToStringTryParse(dr["DESC_COORDINACION"]);
                        o_Trabajador.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Trabajador.DESC_TIPO_CONTRATO = DataUtil.ObjectToStringTryParse(dr["TIPO"]);
                        l_Trabajador.Add(o_Trabajador);
                    }
                    o_Oaci.l_T_GENM_TRABAJADOR = l_Trabajador;

                    List<T_GENM_INFORME_OACI> l_Informe = new List<T_GENM_INFORME_OACI>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                        o_Informe.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Informe.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToIntTryParse(dr["ID_DIRECCION_MTC_RRHH"]);
                        o_Informe.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA_RRHH"]);
                        o_Informe.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Informe.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Informe.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_SEGUIMIENTO_OACI"]);
                        l_Informe.Add(o_Informe);
                    }
                    o_Oaci.l_T_GENM_INFORME_OACI = l_Informe;

                    List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_ANO o_T_Anio = new T_MAE_ANO();
                        o_T_Anio.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_T_Anio.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Anio.Add(o_T_Anio);
                    }
                    o_Oaci.l_T_MAE_ANO = l_Anio;

                    cn.Close();

                    return o_Oaci;
                }
            }
        }
    }
}
