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
    public class T_GENM_CAPACITACION_PERSONAL_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_curso_personal(T_GENM_CAPACITACION_PERSONAL o_Personal)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_curso_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Esfera", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_ESFERA_INSTRUCCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Curso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_CURSO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_ANO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_MES.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Institucion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_INSTITUCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_CIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.HORAS;
                    cmd.Parameters.Add("In_Minutos", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.MINUTOS;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Personal.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Capacitacion", OracleDbType.Varchar2, 8).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());
                    result.Add("Id_Capacitacion", cmd.Parameters[14].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_pagina_cursos_personal(string In_Trabajador, int NumPag = 1, int CantRegxPag = 5)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pagina_cursos_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Trabajador.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Cursos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAPACITACION_PERSONAL> T_GENM_CAPACITACION = new List<T_GENM_CAPACITACION_PERSONAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAPACITACION_PERSONAL o_T_GENM_CAPACITACION = new T_GENM_CAPACITACION_PERSONAL();
                        o_T_GENM_CAPACITACION.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CAPACITACION.DESC_ANIO = dr["DESC_ANIO"].ToString();
                        o_T_GENM_CAPACITACION.DESC_MES = dr["DESC_MES"].ToString();
                        o_T_GENM_CAPACITACION.DESC_ESFERA = dr["DESC_ESFERA"].ToString();
                        o_T_GENM_CAPACITACION.DESC_INSTITUCION = dr["DESC_INSTITUCION"].ToString();
                        o_T_GENM_CAPACITACION.DESC_CURSO = dr["DESC_CURSO"].ToString();
                        o_T_GENM_CAPACITACION.DESC_PAIS = dr["DESC_PAIS"].ToString();
                        o_T_GENM_CAPACITACION.HORAS_MINUTOS = dr["HORAS"].ToString() + ":" + dr["MINUTOS"].ToString();
                        o_T_GENM_CAPACITACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        T_GENM_CAPACITACION.Add(o_T_GENM_CAPACITACION);
                    }

                    cn.Close();
                    return T_GENM_CAPACITACION;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_cursos(T_GENM_CAPACITACION_PERSONAL o_Personal)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_elimina_cursos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Capacitacion_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_CAPACITACION_PERSONAL.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Personal.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public BEReporteCapacitacionPersonal prd_select_reporte_personal()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_select_reporte_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Curso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("Out_Cur_Esfera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Institucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteCapacitacionPersonal BEReporteCapacitacion = new BEReporteCapacitacionPersonal();

                    List<T_GENM_COORDINACION_TECNICA> l_T_Genm_CT = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_CT.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }


                    List<T_MAE_ANO> l_T_Mae_Ano = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Ano.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_CURSO> l_T_Mae_Curso = new List<T_MAE_CURSO>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Curso.Add(
                            new T_MAE_CURSO()
                            {
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XID_CURSO = CShrapEncryption.EncryptString(dr["ID_CURSO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_ESFERA_INSTRUCCION> l_T_Mae_EsferaInstruccion = new List<T_MAE_ESFERA_INSTRUCCION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_EsferaInstruccion.Add(
                            new T_MAE_ESFERA_INSTRUCCION()
                            {
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XID_ESFERA_INSTRUCCION = CShrapEncryption.EncryptString(dr["ID_ESFERA_INSTRUCCION"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_INSTITUCION> l_T_Mae_Institucion = new List<T_MAE_INSTITUCION>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Institucion.Add(
                            new T_MAE_INSTITUCION()
                            {
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XID_INSTITUCION = CShrapEncryption.EncryptString(dr["ID_INSTITUCION"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PAIS> l_T_GenmPais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_GenmPais.Add(
                            new T_GENM_PAIS()
                            {
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    BEReporteCapacitacion.T_Genm_CT = l_T_Genm_CT;
                    BEReporteCapacitacion.T_Mae_Ano = l_T_Mae_Ano;
                    BEReporteCapacitacion.T_Mae_Mes = l_T_Mae_Mes;
                    BEReporteCapacitacion.T_Mae_Curso = l_T_Mae_Curso;

                    BEReporteCapacitacion.l_T_Mae_EsferaInstruccion = l_T_Mae_EsferaInstruccion;
                    BEReporteCapacitacion.l_T_Mae_Institucion = l_T_Mae_Institucion;
                    BEReporteCapacitacion.l_T_GenmPais = l_T_GenmPais;

                    cn.Close();
                    return BEReporteCapacitacion;
                }
            }
        }

        public BEReporteCapacitacionPersonal prd_rpt_personal_dgac(string Id_Nombre, string Id_Coordinacion_Tecnica, string Id_Anio, string Id_Mes, string Id_Curso, string Id_Esfera, string Id_Institucion, string Id_Pais)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_rpt_personal_dgac", cn))
                {

                    string CT = Id_Coordinacion_Tecnica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.ToString().Trim(), VariablesWeb.AuthKey);
                    string ANIO = Id_Anio.Equals(string.Empty) == true ? "0" : Id_Anio;
                    string MES = Id_Mes.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Mes.ToString().Trim(), VariablesWeb.AuthKey);
                    string CURSO = Id_Curso.Equals(string.Empty) == true ? "0" : Id_Curso;

                    string ESFERA = Id_Esfera.Equals(string.Empty) == true ? "0" : Id_Esfera;
                    string INSTITUCION = Id_Institucion.Equals(string.Empty) == true ? "0" : Id_Institucion;
                    string PAIS = Id_Pais.Equals(string.Empty) == true ? "0" : Id_Pais;

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Nombre.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinacion_tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CT.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = ANIO;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(MES);
                    cmd.Parameters.Add("In_Id_Curso", OracleDbType.Varchar2, ParameterDirection.Input).Value = CURSO;

                    cmd.Parameters.Add("In_Id_Esfera", OracleDbType.Varchar2, ParameterDirection.Input).Value = ESFERA;
                    cmd.Parameters.Add("In_Id_Institucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = INSTITUCION;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAIS;

                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteCapacitacionPersonal BEReporteCapacitacionPersonal = new BEReporteCapacitacionPersonal();

                    List<T_GENM_CAPACITACION_PERSONAL> l_T_Capacitacion_Personal = new List<T_GENM_CAPACITACION_PERSONAL>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAPACITACION_PERSONAL obj = new T_GENM_CAPACITACION_PERSONAL();

                        obj.ID_TRABAJADOR = Convert.ToInt32(dr["ID_CAPACITACION_PERSONAL"]);
                        obj.NOMBRE_PERSONAL = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        obj.DESC_CT = DataUtil.ObjectToStringTryParse(dr["DESC_CT"]);
                        obj.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        obj.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        obj.DESC_CURSO = DataUtil.ObjectToStringTryParse(dr["DESC_CURSO"]);
                        obj.DESC_PAIS = DataUtil.ObjectToStringTryParse(dr["DESC_PAIS"]);
                        obj.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        obj.DESC_ESFERA = DataUtil.ObjectToStringTryParse(dr["DESC_INSTRUCCION"]);
                        obj.DESC_INSTITUCION = DataUtil.ObjectToStringTryParse(dr["DESC_INSTITUCION"]);
                        obj.HORAS_MINUTOS = DataUtil.ObjectToStringTryParse(dr["HORAS_MINUTOS"]);
                        obj.HORAS = DataUtil.ObjectToIntTryParse(dr["HORAS"]);
                        obj.MINUTOS = DataUtil.ObjectToIntTryParse(dr["MINUTOS"]);
                        l_T_Capacitacion_Personal.Add(obj);
                    }




                    BEReporteCapacitacionPersonal.l_T_Genm_Capacitacion_Personal = l_T_Capacitacion_Personal;

                    cn.Close();
                    return BEReporteCapacitacionPersonal;
                }
            }
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_lista_cursos_personal(string In_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_lista_cursos_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Trabajador.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Cursos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAPACITACION_PERSONAL> T_GENM_CAPACITACION = new List<T_GENM_CAPACITACION_PERSONAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAPACITACION_PERSONAL o_T_GENM_CAPACITACION = new T_GENM_CAPACITACION_PERSONAL();
                        o_T_GENM_CAPACITACION.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CAPACITACION.DESC_ANIO = DataUtil.NullString(dr["DESC_ANIO"]);
                        o_T_GENM_CAPACITACION.DESC_MES = DataUtil.NullString(dr["DESC_MES"]);
                        o_T_GENM_CAPACITACION.DESC_ESFERA = DataUtil.NullString(dr["DESC_ESFERA"]);
                        o_T_GENM_CAPACITACION.DESC_INSTITUCION = DataUtil.NullString(dr["DESC_INSTITUCION"]);
                        o_T_GENM_CAPACITACION.DESC_CURSO = DataUtil.NullString(dr["DESC_CURSO"]);
                        o_T_GENM_CAPACITACION.DESC_PAIS = DataUtil.NullString(dr["DESC_PAIS"]);
                        o_T_GENM_CAPACITACION.HORAS_MINUTOS = dr["HORAS"].ToString() + ":" + dr["MINUTOS"].ToString();
                        o_T_GENM_CAPACITACION.FLG_CATEGORIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CATEGORIZADO"]));

                        o_T_GENM_CAPACITACION.DESC_CATEGORIA = DataUtil.NullString(dr["DESC_CATEGORIA"]);
                        o_T_GENM_CAPACITACION.DESC_ESPECIALIDAD = DataUtil.NullString(dr["DESC_ESPECIALIDAD"]);

                        o_T_GENM_CAPACITACION.DESC_CAT_ESP = o_T_GENM_CAPACITACION.DESC_ESPECIALIDAD.Trim().Length > 0 ? o_T_GENM_CAPACITACION.DESC_CATEGORIA + "  (" + o_T_GENM_CAPACITACION.DESC_ESPECIALIDAD + ")" : o_T_GENM_CAPACITACION.DESC_CATEGORIA;

                        o_T_GENM_CAPACITACION.FLG_FILE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FILE"]));
                        o_T_GENM_CAPACITACION.XID_CAPACITACION_FILE = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_FILE"].ToString().Trim(), VariablesWeb.AuthKey);

                        T_GENM_CAPACITACION.Add(o_T_GENM_CAPACITACION);
                    }

                    cn.Close();
                    return T_GENM_CAPACITACION;
                }
            }
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_detalle_personal(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_detalle_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Capacitacion_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAPACITACION_PERSONAL> l_TGENM_CAPACITACION_PERSONAL = new List<T_GENM_CAPACITACION_PERSONAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAPACITACION_PERSONAL o_TGENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL();
                        o_TGENM_CAPACITACION_PERSONAL.ID_CAPACITACION_PERSONAL = 0;
                        o_TGENM_CAPACITACION_PERSONAL.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAPACITACION_PERSONAL.XID_ANO = dr["ID_ANO"].Equals(string.Empty) == true ? "0" : CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAPACITACION_PERSONAL.XID_MES = dr["ID_MES"].Equals(string.Empty) == true ? "0" : CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAPACITACION_PERSONAL.XID_ESFERA_INSTRUCCION = dr["ID_ESFERA_INSTRUCCION"].Equals(string.Empty) == true ? "0" : CShrapEncryption.EncryptString(dr["ID_ESFERA_INSTRUCCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAPACITACION_PERSONAL.XID_CURSO = dr["ID_CURSO"].Equals(string.Empty) == true ? "0" : CShrapEncryption.EncryptString(dr["ID_CURSO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAPACITACION_PERSONAL.XID_INSTITUCION = dr["ID_INSTITUCION"].Equals(string.Empty) == true ? "0" : CShrapEncryption.EncryptString(dr["ID_INSTITUCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAPACITACION_PERSONAL.XID_CIUDAD = (DataUtil.ObjectToStringTryParse(dr["DESC_PAIS"]) == "" || DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]) == "") ? "" : (CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) + "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_TGENM_CAPACITACION_PERSONAL.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_TGENM_CAPACITACION_PERSONAL.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_TGENM_CAPACITACION_PERSONAL.DESC_ESFERA = DataUtil.ObjectToStringTryParse(dr["DESC_ESFERA"]);
                        o_TGENM_CAPACITACION_PERSONAL.DESC_CURSO = DataUtil.ObjectToStringTryParse(dr["DESC_CURSO"]);
                        o_TGENM_CAPACITACION_PERSONAL.DESC_INSTITUCION = DataUtil.ObjectToStringTryParse(dr["DESC_INSTITUCION"]);
                        o_TGENM_CAPACITACION_PERSONAL.DESC_CIUDAD = (DataUtil.ObjectToStringTryParse(dr["DESC_PAIS"]) == "" || DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]) == "") ? "" : ("PAIS: " + DataUtil.ObjectToStringTryParse(dr["DESC_PAIS"]) + " - CIUDAD: " + DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]));
                        o_TGENM_CAPACITACION_PERSONAL.HORAS = DataUtil.ObjectToIntTryParse(dr["HORAS"]);
                        o_TGENM_CAPACITACION_PERSONAL.MINUTOS = DataUtil.ObjectToIntTryParse(dr["MINUTOS"]);
                        l_TGENM_CAPACITACION_PERSONAL.Add(o_TGENM_CAPACITACION_PERSONAL);
                    }

                    cn.Close();
                    return l_TGENM_CAPACITACION_PERSONAL;

                }
            }
        }

        public Dictionary<string, object> prd_update_curso_personal(T_GENM_CAPACITACION_PERSONAL o_Personal)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_update_curso_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Capacitacion_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_CAPACITACION_PERSONAL.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Esfera", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_ESFERA_INSTRUCCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Curso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_CURSO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_ANO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_MES.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Institucion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_INSTITUCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Personal.XID_CIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.HORAS;
                    cmd.Parameters.Add("In_Minutos", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.MINUTOS;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Personal.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Personal.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());
                    result.Add("Id_Capacitacion", CShrapEncryption.DecryptString(o_Personal.XID_CAPACITACION_PERSONAL,VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_CATEGORIA_CURSOS(T_GENM_CAPACITACION_PERSONAL obj_CAPACITACION, XElement xEleCapacitacion, XElement xEleEspecialidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CAT_CURSOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleCapacitacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleCapacitacion.ToString();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_CAPACITACION.XID_CATEGORIA_CAPACITACION, VariablesWeb.AuthKey));
                    /*cmd.Parameters.Add("In_Id_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(obj_CAPACITACION.XID_DPROGRAMA_CAPACITACION).Length==0? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_CAPACITACION.XID_DPROGRAMA_CAPACITACION, VariablesWeb.AuthKey));*/
                    cmd.Parameters.Add("In_EleEspecialidad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEspecialidad.ToString();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_CAPACITACION.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_CAPACITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj_CAPACITACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_CAPACITACION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> PRD_UNSELECT_CATEGORIA_CURSOS(T_GENM_HCAPACITACION_PERSONAL obj_HCAPACITACION, XElement xEleCapacitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UNSELECT_CATEGORIA_CURSOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleCapacitacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleCapacitacion.ToString();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_HCAPACITACION.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(obj_HCAPACITACION.OBSERVACION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_HCAPACITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj_HCAPACITACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_HCAPACITACION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_lista_BAndeja_cursos_personal(string In_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pag_Bande_cursos_pers", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Trabajador.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Cursos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAPACITACION_PERSONAL> T_GENM_CAPACITACION = new List<T_GENM_CAPACITACION_PERSONAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAPACITACION_PERSONAL o_T_GENM_CAPACITACION = new T_GENM_CAPACITACION_PERSONAL();
                        o_T_GENM_CAPACITACION.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CAPACITACION.DESC_ANIO = dr["DESC_ANIO"].ToString();
                        o_T_GENM_CAPACITACION.DESC_MES = dr["DESC_MES"].ToString();
                        o_T_GENM_CAPACITACION.DESC_ESFERA = dr["DESC_ESFERA"].ToString();
                        o_T_GENM_CAPACITACION.DESC_INSTITUCION = dr["DESC_INSTITUCION"].ToString();
                        o_T_GENM_CAPACITACION.DESC_CURSO = dr["DESC_CURSO"].ToString();
                        o_T_GENM_CAPACITACION.DESC_PAIS = dr["DESC_PAIS"].ToString();
                        o_T_GENM_CAPACITACION.HORAS_MINUTOS = dr["HORAS"].ToString() + ":" + dr["MINUTOS"].ToString();
                        T_GENM_CAPACITACION.Add(o_T_GENM_CAPACITACION);
                    }

                    cn.Close();
                    return T_GENM_CAPACITACION;
                }
            }
        }

        public List<T_GENM_CAPACITACION_PERSONAL> PRD_LISTA_CURSOS_CATEGORIZADOS_PERSONAL(string XID_TRABAJADOR, string XID_CATEGORIA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_LISTA_CURSOS_CAT_PERSONAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(XID_CATEGORIA_CAPACITACION).Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_CATEGORIA_CAPACITACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Cursos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAPACITACION_PERSONAL> T_GENM_CAPACITACION = new List<T_GENM_CAPACITACION_PERSONAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAPACITACION_PERSONAL o_T_GENM_CAPACITACION = new T_GENM_CAPACITACION_PERSONAL();
                        o_T_GENM_CAPACITACION.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CAPACITACION.DESC_ANIO = dr["DESC_ANIO"].ToString();
                        o_T_GENM_CAPACITACION.DESC_MES = dr["DESC_MES"].ToString();
                        o_T_GENM_CAPACITACION.DESC_ESFERA = dr["DESC_ESFERA"].ToString();
                        o_T_GENM_CAPACITACION.DESC_INSTITUCION = dr["DESC_INSTITUCION"].ToString();
                        o_T_GENM_CAPACITACION.DESC_CURSO = dr["DESC_CURSO"].ToString();
                        o_T_GENM_CAPACITACION.DESC_PAIS = dr["DESC_PAIS"].ToString();
                        o_T_GENM_CAPACITACION.HORAS_MINUTOS = dr["HORAS"].ToString() + ":" + dr["MINUTOS"].ToString();
                        T_GENM_CAPACITACION.Add(o_T_GENM_CAPACITACION);
                    }

                    cn.Close();
                    return T_GENM_CAPACITACION;
                }
            }
        }

        public T_GENM_CAPACITACION_PERSONAL PRD_MSELECT_CURSO_CAPACITACION(string XID_CAPACITACION_PERSONAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_CURSO_CAPACITACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CapacitacionPersonal", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_CAPACITACION_PERSONAL.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Capacitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Categorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cut_Especialidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CAPACITACION_PERSONAL o_GENM_CAPACITACION_PERSONAL = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL();
                        o_GENM_CAPACITACION_PERSONAL.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CAPACITACION_PERSONAL.DESC_ANIO = dr["DESC_ANIO"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_MES = dr["DESC_MES"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_ESFERA = dr["DESC_ESFERA"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_INSTITUCION = dr["DESC_INSTITUCION"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_CURSO = dr["DESC_CURSO"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_PAIS = dr["DESC_PAIS"].ToString() + " - " + dr["DESC_CIUDAD"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_CATEGORIA = dr["DESC_CATEGORIZACION"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.HORAS_MINUTOS = dr["HORAS"].ToString() + ":" + dr["MINUTOS"].ToString();
                        o_GENM_CAPACITACION_PERSONAL.DESC_ESPECIALIDAD = DataUtil.NullString(dr["NOMBRE_ESPECIALIDAD"]);
                        //o_GENM_CAPACITACION_PERSONAL.FLG_ESPECIALIDAD = DataUtil.NullString(o_GENM_CAPACITACION_PERSONAL.DESC_ESPECIALIDAD).Length>0?true:false; 
                    }


                    if (o_GENM_CAPACITACION_PERSONAL!=null)
                    {
                        T_GENM_HCAPACITACION_PERSONAL o_GENM_HCAPACITACION_PERSONAL = null;
                        foreach (DataRow dr1 in ds.Tables[1].Rows)
	                    {
		                   o_GENM_HCAPACITACION_PERSONAL  = new T_GENM_HCAPACITACION_PERSONAL();
                            o_GENM_HCAPACITACION_PERSONAL.USUARIO = dr1["LOGIN"].ToString();
                            o_GENM_HCAPACITACION_PERSONAL.FULL_NAME = dr1["FULL_NAME"].ToString();
                            o_GENM_HCAPACITACION_PERSONAL.FECHA_CATEGORIZACION = dr1["FEC_REG"].ToString();
	                    }


                        List<T_GEND_PROGRAMA_ESPECIALIDAD> L_T_GEND_PROGRAMA_ESPECIALIDAD = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();
                        T_GEND_PROGRAMA_ESPECIALIDAD o_T_GEND_PROGRAMA_ESPECIALIDAD = null;
                        foreach (DataRow dr2 in ds.Tables[2].Rows)
	                    {
                            if (DataUtil.NullString(dr2["NOMBRE_ESPECIALIDAD"].ToString()).Length>0)
                            {
                                o_T_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                                o_T_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr2["ID_DPROGRAMA_ESPECIALIDAD"].ToString(), VariablesWeb.AuthKey);
                                o_T_GEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD = DataUtil.NullString(dr2["NOMBRE_ESPECIALIDAD"].ToString());
                                L_T_GEND_PROGRAMA_ESPECIALIDAD.Add(o_T_GEND_PROGRAMA_ESPECIALIDAD);
                            }
		                   
	                    }


                        o_GENM_CAPACITACION_PERSONAL.o_GENM_HCAPACITACION_PERSONAL = o_GENM_HCAPACITACION_PERSONAL;
                        o_GENM_CAPACITACION_PERSONAL.L_T_GEND_PROGRAMA_ESPECIALIDAD = L_T_GEND_PROGRAMA_ESPECIALIDAD;
                    }


                    cn.Close();
                    return o_GENM_CAPACITACION_PERSONAL;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERTA_FILE(T_GENM_CAPACITACION_FILE obj_CapacitacionFile)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERTA_FILE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Capacitacion_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_CapacitacionFile.XID_CAPACITACION_PERSONAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = obj_CapacitacionFile.NOM_FILE.Trim();
                    cmd.Parameters.Add("In_Desc_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = obj_CapacitacionFile.DESC_FILE.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_CapacitacionFile.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_CapacitacionFile.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(obj_CapacitacionFile.ID_USUARIO_REG);
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_CapacitacionFile.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public T_GENM_CAPACITACION_FILE PRD_DETALLE_CAP_DIGITAL(string XID_CAPACITACION_FILE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DETALLE_CAP_DIGITAL", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Capacitacion_File", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_CAPACITACION_FILE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Digital", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CAPACITACION_FILE o_GENM_CAPACITACION_FILE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_CAPACITACION_FILE = new T_GENM_CAPACITACION_FILE();
                        o_GENM_CAPACITACION_FILE.XID_CAPACITACION_FILE = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_FILE"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CAPACITACION_FILE.NOM_FILE = dr["NOM_FILE"].ToString();
                        o_GENM_CAPACITACION_FILE.DESC_FILE = dr["DESC_FILE"].ToString();
                    }

                    cn.Close();

                    return o_GENM_CAPACITACION_FILE;
                }
            }
        }

    }
}
