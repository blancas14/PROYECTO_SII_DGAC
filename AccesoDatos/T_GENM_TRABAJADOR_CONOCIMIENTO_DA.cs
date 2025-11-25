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
    public class T_GENM_TRABAJADOR_CONOCIMIENTO_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_KNOW_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_KNOW_UNI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_RegTitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.REG_TITULO);
                    cmd.Parameters.Add("In_GradoInstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Id_Titulo_Profesional", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TITULO_PROFESIONAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Estidad_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_KNOW_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_KNOW_UNI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TIPO_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_RegTitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.REG_TITULO);
                    cmd.Parameters.Add("In_GradoInstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Id_Titulo_Profesional", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TITULO_PROFESIONAL, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Estidad_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public List<T_GENM_TRABAJADOR_CONOCIMIENTO> PRD_PAG_CONOCIMIENTO(T_GENM_TRABAJADOR_CONOCIMIENTO obj_COnocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_CONOCIMIENTO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(obj_COnocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(obj_COnocimiento.XID_TIPO_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Conocimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR_CONOCIMIENTO> l_GENM_TRABAJADOR_CONOCIMIENTO = new List<T_GENM_TRABAJADOR_CONOCIMIENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR_CONOCIMIENTO o_GENM_TRABAJADOR_CONOCIMIENTO = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TRABAJADOR_CONOCIMIENTO = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_CONOCIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TIPO_CONOCIMIENTO = DataUtil.ObjectToInt32(dr["ID_TIPO_CONOCIMIENTO"].ToString());
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TIPO_CONOCIMIENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONOCIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_HTRABAJADOR = CShrapEncryption.EncryptString(dr["ID_HTRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ENTIDAD_CONOCIMIENTO = DataUtil.NullStringUpper(dr["ENTIDAD_CONOCIMIENTO"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.REG_TITULO = DataUtil.NullString(dr["REG_TITULO"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.GRADO_INSTRUCCION = DataUtil.ObjectToInt32(dr["GRADO_INSTRUCCION"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_GRADO_INSTRUCCION = DataUtil.NullString(dr["DESC_GRADO_INSTRUCCION"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TITULO_PROFESIONAL = DataUtil.ObjectToInt32(dr["ID_TITULO_PROFESIONAL"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_TITULO_PROFESIONAL = DataUtil.NullString(dr["DESC_TITULO_PROFESIONAL"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.FECHA_INICIO = DataUtil.NullString(dr["FECHA_INGRESO"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.FECHA_FIN = DataUtil.NullString(dr["FECHA_TERMINO"]).ToString();

                        o_GENM_TRABAJADOR_CONOCIMIENTO.NOMBRE_CARRERA = DataUtil.NullString(dr["NOMBRE_CARRERA"]).ToString();

                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TIPO_MODALIDAD = DataUtil.ObjectToInt32(dr["ID_TIPO_MODALIDAD"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_TIPO_MODALIDAD = DataUtil.NullString(dr["DESC_TIPO_MODALIDAD"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_MODALIDAD = DataUtil.NullString(dr["DESC_MODALIDAD"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TIPO_PARTICIPACION = DataUtil.ObjectToInt32(dr["ID_TIPO_PARTICIPACION"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_TIPO_PARTICIPACION = DataUtil.NullString(dr["DESC_TIPO_PARTICIPACION"]).ToString();

                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TRABAJADOR_FILE_CONOCIMIENT = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR_FILE_CONOCIMIENT"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TRABAJADOR_FILE_CONOCIMIENT = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_FILE_CONOCIMIENT"].ToString(), VariablesWeb.AuthKey);

                        l_GENM_TRABAJADOR_CONOCIMIENTO.Add(o_GENM_TRABAJADOR_CONOCIMIENTO);
                    }

                    cn.Close();
                    return l_GENM_TRABAJADOR_CONOCIMIENTO;
                }
            }
        }

        public T_GENM_TRABAJADOR_CONOCIMIENTO PRD_MSELECT_CONOCIMIENTO(string XID_TRABAJADOR_CONOCIMIENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_CONOCIMIENTO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador_Know", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Conocimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRABAJADOR_CONOCIMIENTO o_GENM_TRABAJADOR_CONOCIMIENTO = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_TRABAJADOR_CONOCIMIENTO = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TRABAJADOR_CONOCIMIENTO = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_CONOCIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TIPO_CONOCIMIENTO = DataUtil.ObjectToInt32(dr["ID_TIPO_CONOCIMIENTO"].ToString());
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TIPO_CONOCIMIENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONOCIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_HTRABAJADOR = CShrapEncryption.EncryptString(dr["ID_HTRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ENTIDAD_CONOCIMIENTO = DataUtil.NullStringUpper(dr["ENTIDAD_CONOCIMIENTO"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.REG_TITULO = DataUtil.NullString(dr["REG_TITULO"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.GRADO_INSTRUCCION = DataUtil.ObjectToInt32(dr["GRADO_INSTRUCCION"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_GRADO_INSTRUCCION = DataUtil.NullString(dr["DESC_GRADO_INSTRUCCION"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TITULO_PROFESIONAL = DataUtil.ObjectToInt32(dr["ID_TITULO_PROFESIONAL"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TITULO_PROFESIONAL = CShrapEncryption.EncryptString(dr["ID_TITULO_PROFESIONAL"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_TITULO_PROFESIONAL = DataUtil.NullString(dr["DESC_TITULO_PROFESIONAL"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.FECHA_INICIO = DataUtil.NullString(dr["FECHA_INGRESO"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.FECHA_FIN = DataUtil.NullString(dr["FECHA_TERMINO"]).ToString();

                        o_GENM_TRABAJADOR_CONOCIMIENTO.NOMBRE_CARRERA = DataUtil.NullString(dr["NOMBRE_CARRERA"]).ToString();

                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TIPO_MODALIDAD = DataUtil.ObjectToInt32(dr["ID_TIPO_MODALIDAD"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TIPO_MODALIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_MODALIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_TIPO_MODALIDAD = DataUtil.NullString(dr["DESC_TIPO_MODALIDAD"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_MODALIDAD = DataUtil.NullString(dr["DESC_MODALIDAD"]).ToString();
                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TIPO_PARTICIPACION = DataUtil.ObjectToInt32(dr["ID_TIPO_PARTICIPACION"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TIPO_PARTICIPACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PARTICIPACION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.DESC_TIPO_PARTICIPACION = DataUtil.NullString(dr["DESC_TIPO_PARTICIPACION"]).ToString();

                        o_GENM_TRABAJADOR_CONOCIMIENTO.ID_TRABAJADOR_FILE_CONOCIMIENT = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR_FILE_CONOCIMIENT"]);
                        o_GENM_TRABAJADOR_CONOCIMIENTO.XID_TRABAJADOR_FILE_CONOCIMIENT = DataUtil.NullString(dr["DESC_TIPO_MODALIDAD"]).ToString();

                    }

                    cn.Close();
                    return o_GENM_TRABAJADOR_CONOCIMIENTO;
                }
            }
        }

        public T_GENM_TR_FILE_EXPERIENCIA PRD_MSELECT_FILE_KNOW(T_GENM_TR_FILE_EXPERIENCIA o_T_GENM_TR_FILE_EXPERIENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_FILE_KNOW", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador_FIle_know", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_TR_FILE_EXPERIENCIA.XID_TRABAJADOR_FILE_EXP.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_File_know", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TR_FILE_EXPERIENCIA obj_T_GENM_TR_FILE_EXPERIENCIA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_TR_FILE_EXPERIENCIA = new T_GENM_TR_FILE_EXPERIENCIA();
                        obj_T_GENM_TR_FILE_EXPERIENCIA.XID_TRABAJADOR_EXPERIENCIA = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_CONOCIMIENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TR_FILE_EXPERIENCIA.XID_TRABAJADOR_FILE_EXP = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_FILE_CONOCIMIENT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TR_FILE_EXPERIENCIA.NOMBRE_ARCHIVO = DataUtil.NullString(dr["NOMBRE_ARCHIVO"]);
                        obj_T_GENM_TR_FILE_EXPERIENCIA.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);

                    }

                    cn.Close();
                    return obj_T_GENM_TR_FILE_EXPERIENCIA;

                }
            }
        }

        public Dictionary<string, object> PRD_REMOVE_CONOCIMIENTO_TR(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_REMOVE_CONOCIMIENTO_TR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_In_Trabajador_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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


        public Dictionary<string, object> PRD_INSERT_KNOW_NO_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_KNOW_NO_UNI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_TituloProfesional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_KNOW_NO_UNI(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_KNOW_NO_UNI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_TituloProfesional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_ESCOLARES(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_ESCOLARES", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Id_Grado_Instruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_ESCOLARES(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_ESCOLARES", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Id_Grado_Instruccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_ESPECIALIZACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_ESPECIALIZACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_ESPECIALIZACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_ESPECIALIZACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_SEMINARIO(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_SEMINARIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Id_Tipo_Participacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TIPO_PARTICIPACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_SEMINARIO(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_SEMINARIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Id_Tipo_Participacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TIPO_PARTICIPACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_EntidadConocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_FIN);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> PRD_INSERT_PUBLICACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_PUBLICACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Modalidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.DESC_MODALIDAD);
                    cmd.Parameters.Add("In_RegTitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.REG_TITULO);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_PUBLICACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_PUBLICACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Conocimiento.FECHA_INICIO);
                    cmd.Parameters.Add("In_Modalidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.DESC_MODALIDAD);
                    cmd.Parameters.Add("In_RegTitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.REG_TITULO);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_INFORMATICA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_INFORMATICA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Tipo_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.DESC_MODALIDAD);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Id_GradoInstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_INFORMATICA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_INFORMATICA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Tipo_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.DESC_MODALIDAD);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Id_GradoInstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_IDIOMA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_IDIOMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Entidad_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Id_GradoInstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_IDIOMA(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_IDIOMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Entidad_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Id_GradoInstruccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.GRADO_INSTRUCCION);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public Dictionary<string, object> PRD_INSERT_ASOCIACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_ASOCIACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Entidad_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.REG_TITULO);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_ASOCIACION(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_ASOCIACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Conocimiento.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Conocimiento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Conocimiento.XID_TIPO_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Entidad_Conocimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_NombreEspecialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.NOMBRE_CARRERA);
                    cmd.Parameters.Add("In_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Conocimiento.REG_TITULO);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Conocimiento.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Conocimiento.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Conocimiento.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Conocimiento.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
