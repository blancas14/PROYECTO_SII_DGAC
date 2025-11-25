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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_DIRECCION_COORDINACION_DA : BaseConexion
    {
        public List<T_GEND_DIRECCION_COORDINACION> PRD_PAG_DIREC_COORDINACION_MTC(string ID_DIRECCION_DGAC, string ID_COORDINACION_TECNICA, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_DIREC_COORDINACION_MTC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_DIRECCION_DGAC);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cur_Dir_Coordinacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION = new List<T_GEND_DIRECCION_COORDINACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_DIRECCION_COORDINACION o_T_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();
                        o_T_GEND_DIRECCION_COORDINACION.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_GEND_DIRECCION_COORDINACION.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_DIRECCION_COORDINACION.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_GEND_DIRECCION_COORDINACION.DES_DIRECCION = dr["DESC_DIRECCION"].ToString().Trim();
                        o_T_GEND_DIRECCION_COORDINACION.DES_COORDINACION = dr["DESC_COORDINACION"].ToString().Trim();
                        o_T_GEND_DIRECCION_COORDINACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        o_T_GEND_DIRECCION_COORDINACION.COUNT_ESPECIALIDAD = Convert.ToBoolean(Convert.ToInt16(dr["COUNT_ESPECIALIDAD"].ToString().Trim()));
                        o_T_GEND_DIRECCION_COORDINACION.COUNT_PROGRAMA = Convert.ToBoolean(Convert.ToInt16(dr["COUNT_PROGRAMA"].ToString().Trim()));

                        o_T_GEND_DIRECCION_COORDINACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_DIRECCION_COORDINACION.Add(o_T_GEND_DIRECCION_COORDINACION);
                    }

                    cn.Close();
                    return l_GEND_DIRECCION_COORDINACION;
                }
            }
        }

        public T_GEND_DIRECCION_COORDINACION PRD_RPT_SELECT_CONTROL_CAPACITACION(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_VIEW_CONTROL_CAPACITACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_DireccionMTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(XID_DIRECCION_MTC);
                    cmd.Parameters.Add("In_CoordinacionTecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(XID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cur_Trabajadores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Especializacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();
                    List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();
                    T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_GENM_TRABAJADOR.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_GENM_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]).ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_TRABAJADOR.ID_DIRECCION_MTC = DataUtil.ObjectToInt32(dr["ID_DIRECCION_MTC"]);
                        o_GENM_TRABAJADOR.DIRECCION_MTC = DataUtil.NullString(dr["DESC_DIRECCION"]);
                        o_GENM_TRABAJADOR.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_GENM_TRABAJADOR.COORDINACION_TECNICA = DataUtil.NullString(dr["DESC_COORDINACION"]);
                        o_GENM_TRABAJADOR.FULLNAME_PERSONA_NATURAL = DataUtil.NullString(dr["NOMBRE_TRABAJADOR"]);
                        l_GENM_TRABAJADOR.Add(o_GENM_TRABAJADOR);
                    }

                    foreach (DataRow dr1 in ds.Tables[1].Rows)
                    {
                        T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                        o_GEND_PROGRAMA_ESPECIALIDAD.ID_DPROGRAMA_ESPECIALIDAD = DataUtil.ObjectToInt32(dr1["ID_DPROGRAMA_ESPECIALIDAD"]);
                        o_GEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD = DataUtil.NullString(dr1["NOMBRE_ESPECIALIDAD"]);
                        o_GEND_PROGRAMA_ESPECIALIDAD.STR_FRECUENCIA = DataUtil.NullString(dr1["STR_FRECUENCIA"]);

                        l_GEND_PROGRAMA_ESPECIALIDAD.Add(o_GEND_PROGRAMA_ESPECIALIDAD);
                    }

                    o_GEND_DIRECCION_COORDINACION.l_GENM_TRABAJADOR = l_GENM_TRABAJADOR;
                    o_GEND_DIRECCION_COORDINACION.l_GEND_PROGRAMA_ESPECIALIDAD = l_GEND_PROGRAMA_ESPECIALIDAD;


                    return o_GEND_DIRECCION_COORDINACION;
                }
            }
        }

        /// <summary>
        /// MUESTRA REPORTE CONSOLIDADO DE CAPACITACIONES Y ESPECIALIZACIONES
        /// </summary>
        /// <param name="XID_DIRECCION_MTC"></param>
        /// <param name="XID_COORDINACION_TECNICA"></param>
        /// <returns></returns>
        public T_GEND_DIRECCION_COORDINACION PRD_RPT_CONSOLIDADO_CAPACITACION(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_VIEW_CONTROL_CAPACITACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_DireccionMTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_CoordinacionTecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Areas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trabajadores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();
                    List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION = new List<T_GEND_DIRECCION_COORDINACION>();
                    T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    DirectoryEntry DomainUser = new DirectoryEntry();
                    //AREAS INVOLUCRADAS DENTRO DE LA COORDINACION
                    foreach (DataRow dr0 in ds.Tables[0].Rows)
                    {
                        T_GEND_DIRECCION_COORDINACION _o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();
                        _o_GEND_DIRECCION_COORDINACION.ID_DIRECCION_MTC = DataUtil.ObjectToInt32(dr0["ID_DIRECCION_MTC"]);
                        _o_GEND_DIRECCION_COORDINACION.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr0["ID_DIRECCION_MTC"]).ToString(), VariablesWeb.AuthKey);
                        _o_GEND_DIRECCION_COORDINACION.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr0["ID_COORDINACION_TECNICA"]);
                        _o_GEND_DIRECCION_COORDINACION.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr0["ID_COORDINACION_TECNICA"]).ToString(), VariablesWeb.AuthKey);
                        _o_GEND_DIRECCION_COORDINACION.DES_DIRECCION = DataUtil.NullString(dr0["DESC_DIRECCION"]);
                        _o_GEND_DIRECCION_COORDINACION.DES_COORDINACION = DataUtil.NullString(dr0["DESC_COORDINACION"]);

                        l_GEND_DIRECCION_COORDINACION.Add(_o_GEND_DIRECCION_COORDINACION);
                    }

                    //TRABAJADOR DE LA COORDINACION
                    foreach (DataRow dr1 in ds.Tables[1].Rows)
                    {
                        T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_GENM_TRABAJADOR.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr1["ID_TRABAJADOR"]);
                        o_GENM_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr1["ID_TRABAJADOR"]).ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr1["ID_PERSONA_NATURAL"]);
                        o_GENM_TRABAJADOR.ID_DIRECCION_MTC = DataUtil.ObjectToInt32(dr1["ID_DIRECCION_MTC"]);
                        o_GENM_TRABAJADOR.DIRECCION_MTC = DataUtil.NullString(dr1["DESC_DIRECCION"]);
                        o_GENM_TRABAJADOR.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr1["ID_COORDINACION_TECNICA"]);
                        o_GENM_TRABAJADOR.COORDINACION_TECNICA = DataUtil.NullString(dr1["DESC_COORDINACION"]);
                        o_GENM_TRABAJADOR.FULLNAME_PERSONA_NATURAL = DataUtil.NullString(dr1["NOMBRE_TRABAJADOR"]);
                        o_GENM_TRABAJADOR.LOGIN = DataUtil.NullString(dr1["LOGIN"]);

                        DomainUser = ValidDirectory.UserEntry(o_GENM_TRABAJADOR.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_GENM_TRABAJADOR.Add(o_GENM_TRABAJADOR);
                    }

                    

                    o_GEND_DIRECCION_COORDINACION.l_GENM_TRABAJADOR = l_GENM_TRABAJADOR;
                    o_GEND_DIRECCION_COORDINACION.l_GEND_DIRECCION_COORDINACION = l_GEND_DIRECCION_COORDINACION;


                    return o_GEND_DIRECCION_COORDINACION;
                }
            }
        }

        public T_GEND_DIRECCION_COORDINACION PRD_RPT_CONSOLIDADO_CURSOS_ESPECIALIDAD(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_VIEW_CONTROL_ESPECIALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_DireccionMTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_CoordinacionTecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Especializacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();
                    T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    DirectoryEntry DomainUser = new DirectoryEntry();
                    //CURSOS COMPRENDIDOS EN EL PROGRAMA DE ESPECIALIZACION
                    foreach (DataRow dr1 in ds.Tables[0].Rows)
                    {
                        T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                        o_GEND_PROGRAMA_ESPECIALIDAD.ID_DPROGRAMA_ESPECIALIDAD = DataUtil.ObjectToInt32(dr1["ID_DPROGRAMA_ESPECIALIDAD"]);
                        o_GEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD = DataUtil.NullString(dr1["NOMBRE_ESPECIALIDAD"]);
                        o_GEND_PROGRAMA_ESPECIALIDAD.STR_FRECUENCIA = DataUtil.NullString(dr1["STR_FRECUENCIA"]);

                        l_GEND_PROGRAMA_ESPECIALIDAD.Add(o_GEND_PROGRAMA_ESPECIALIDAD);
                    }

                    o_GEND_DIRECCION_COORDINACION.l_GEND_PROGRAMA_ESPECIALIDAD = l_GEND_PROGRAMA_ESPECIALIDAD;


                    return o_GEND_DIRECCION_COORDINACION;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> PRD_GET_COLABORADOR(string XID_DIRECCION_COORDINACION, string NOMBRE_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_TRABAJADOR_COORDI_TEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_TRABAJADOR.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Trabajadores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_TRABAJADOR o_T_GENM_PERSONA_NATURAL = new T_GENM_TRABAJADOR();
                        o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_T_GENM_PERSONA_NATURAL.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        l_T_GENM_TRABAJADOR.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_T_GENM_TRABAJADOR;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_JEFATURA(T_GENM_RESPONSABLE_COORDI_TEC obj_GENM_RESPONSABLE_COORDI_TEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_RESPONSABLE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Responsable_Coordi_Tec", OracleDbType.Int32,ParameterDirection.Input).Value = DataUtil.NullString(obj_GENM_RESPONSABLE_COORDI_TEC.XID_RESPONSABLE_COORDI_TEC).Length==0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_GENM_RESPONSABLE_COORDI_TEC.XID_RESPONSABLE_COORDI_TEC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_GENM_RESPONSABLE_COORDI_TEC.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(obj_GENM_RESPONSABLE_COORDI_TEC.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Situacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GENM_RESPONSABLE_COORDI_TEC.XSITUACION).ToString();
                    cmd.Parameters.Add("In_Flg_Jefatura", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GENM_RESPONSABLE_COORDI_TEC.XSITUACION).ToString();
                    cmd.Parameters.Add("In_Flg_Encargatura", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GENM_RESPONSABLE_COORDI_TEC.FLG_ENCARGATURA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GENM_RESPONSABLE_COORDI_TEC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GENM_RESPONSABLE_COORDI_TEC.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(obj_GENM_RESPONSABLE_COORDI_TEC.ID_USUARIO_REG).ToString();
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_GENM_RESPONSABLE_COORDI_TEC.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string,object>();

                    result.Add("flag",Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString())));
                    result.Add("message",cmd.Parameters[11].Value.ToString());

                    return result;
                }
            }
        }

        public Dictionary<string, object> PRD_REMOVE_CARGO_JEFATURA(T_GENM_RESPONSABLE_COORDI_TEC o_GENM_RESPONSABLE_COORDI_TEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_REMOVE_CARGO_JEFATURA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RESPONSABLE_COORDI_TEC.XID_DIRECCION_COORDINACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RESPONSABLE_COORDI_TEC.XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RESPONSABLE_COORDI_TEC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_RESPONSABLE_COORDI_TEC.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /// <summary>
        /// LISTA LOS COLABORADORES DEL AREA (EXCLUYENDO AL JEFE)
        /// </summary>
        /// <param name="XID_DIRECCION_COORDINACION"></param>
        /// <returns></returns>
        public List<T_GENM_TRABAJADOR> PRD_PAG_COLABORA_DIRCORD_TEC(string XID_DIRECCION_COORDINACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_COLABORA_DIRCORD_TEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dir_Coord_Tec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Colaboradores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_TRABAJADOR o_T_GENM_PERSONA_NATURAL = new T_GENM_TRABAJADOR();
                        o_T_GENM_PERSONA_NATURAL.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = DataUtil.NullString(dr["NOMBRE_COMPLETO"]);
                        o_T_GENM_PERSONA_NATURAL.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.ESPECIALIDAD = DataUtil.NullString(dr["DESC_ESPECIALIDAD"]);
                        o_T_GENM_PERSONA_NATURAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_PERSONA_NATURAL.LOGIN = DataUtil.NullString(dr["LOGIN"]);

                        o_T_GENM_PERSONA_NATURAL.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString(), VariablesWeb.AuthKey);

                        o_T_GENM_PERSONA_NATURAL.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC_RRHH"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString(), VariablesWeb.AuthKey);

                        DomainUser = ValidDirectory.UserEntry(o_T_GENM_PERSONA_NATURAL.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_T_GENM_PERSONA_NATURAL.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_T_GENM_PERSONA_NATURAL.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_T_GENM_TRABAJADOR.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_T_GENM_TRABAJADOR;
                }
            }
        }

    }
}
