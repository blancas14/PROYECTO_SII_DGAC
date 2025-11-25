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
    public class T_GEND_PROGRAMA_ESPECIALIDAD_DA : BaseConexion
    {
        //OBTIENE EL LISTADO DE CURSOS
        public List<T_GEND_PROGRAMA_ESPECIALIDAD> PRD_MSELECT_DPROG_ESPECIALIDAD(string XID_DIRECCION_COORDINACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_DPROG_ESPECIALIDAD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_DPrograma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PROGRAMA_ESPECIALIDAD o_T_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.XID_MPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_MPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_DPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.CONTENIDO_DIRIGIDO = DataUtil.NullString(dr["CONTENIDO_DIRIGIDO"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD = DataUtil.NullString(dr["NOMBRE_ESPECIALIDAD"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.OBJETIVO_ESPECIALIDAD = DataUtil.NullString(dr["OBJETIVO_ESPECIALIDAD"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.FRECUENCIA = DataUtil.ObjectToInt32(dr["FRECUENCIA"]);
                        l_GEND_PROGRAMA_ESPECIALIDAD.Add(o_T_GEND_PROGRAMA_ESPECIALIDAD);
                    }

                    cn.Close();
                    return l_GEND_PROGRAMA_ESPECIALIDAD;
                }
            }
        }

        //INSERTA EL CURSO DE ESPECIALIZACION
        public Dictionary<string, object> PRD_INSERT_DPROG_ESPECIALIDAD(T_GEND_PROGRAMA_ESPECIALIDAD o_TGEND_PROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_DPROG_ESPECIALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DireccionCoordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_PROGRAMA_ESPECIALIDAD.XID_DIRECCION_COORDINACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contenido", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_PROGRAMA_ESPECIALIDAD.CONTENIDO_DIRIGIDO);
                    cmd.Parameters.Add("In_Nombre_Especialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD);
                    cmd.Parameters.Add("In_Objetivo_Especialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_PROGRAMA_ESPECIALIDAD.OBJETIVO_ESPECIALIDAD);
                    cmd.Parameters.Add("In_Frecuencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGEND_PROGRAMA_ESPECIALIDAD.FRECUENCIA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_PROGRAMA_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_PROGRAMA_ESPECIALIDAD.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.FEC_ACT;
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

        //ACTUALIZA EL CURSO DE ESPECIALIZACION
        public Dictionary<string, object> PRD_UPDATE_DPROG_ESPECIALIDAD(T_GEND_PROGRAMA_ESPECIALIDAD o_TGEND_PROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_DPROG_ESPECIALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dprograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contenido", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_PROGRAMA_ESPECIALIDAD.CONTENIDO_DIRIGIDO);
                    cmd.Parameters.Add("In_Nombre_Especialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD);
                    cmd.Parameters.Add("In_Objetivo_Especialidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_PROGRAMA_ESPECIALIDAD.OBJETIVO_ESPECIALIDAD);
                    cmd.Parameters.Add("In_Frecuencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGEND_PROGRAMA_ESPECIALIDAD.FRECUENCIA);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.FEC_ACT;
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

        //ELIMINA EL CURSO DE ESPECIALIZACION
        public Dictionary<string, object> PRD_REMOVE_PROG_ESPECIALIDAD(T_GEND_PROGRAMA_ESPECIALIDAD o_TGEND_PROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_REMOVE_PROG_ESPECIALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dprograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_PROGRAMA_ESPECIALIDAD.FEC_ACT;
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

        //DETALLE DEL CURSO DE ESPECIALIDAD
        public T_GEND_PROGRAMA_ESPECIALIDAD PRD_DETAIL_CURSO_ESPC(T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DETAIL_CURSO_ESPC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DProgramaEspecialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_CursoEsp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PROGRAMA_ESPECIALIDAD obj = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj = new T_GEND_PROGRAMA_ESPECIALIDAD();
                        obj.XID_MPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_MPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.XID_DPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_DPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.CONTENIDO_DIRIGIDO = DataUtil.NullString(dr["CONTENIDO_DIRIGIDO"]);
                        obj.NOMBRE_ESPECIALIDAD = DataUtil.NullString(dr["NOMBRE_ESPECIALIDAD"]);
                        obj.OBJETIVO_ESPECIALIDAD = DataUtil.NullString(dr["OBJETIVO_ESPECIALIDAD"]);
                        obj.FRECUENCIA = DataUtil.ObjectToInt32(dr["FRECUENCIA"]);
                    }

                    cn.Close();
                    return obj;
                }
            }
        }

        public List<T_GEND_PROGRAMA_ESPECIALIDAD> PRD_VIEW_PROG_ESPEC_TRABAJADOR(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_VIEW_PROG_ESPEC_TRABAJADOR", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_TiempoNotificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32((int)EnumNotificacionCurso.PLAZO_NOTIFICACION);
                    cmd.Parameters.Add("Out_Cur_Especializacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();
                    T_GEND_PROGRAMA_ESPECIALIDAD o_T_GEND_PROGRAMA_ESPECIALIDAD = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_DPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.ID_DPROGRAMA_ESPECIALIDAD = Convert.ToInt32(dr["ID_DPROGRAMA_ESPECIALIDAD"].ToString());
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD = DataUtil.NullString(dr["NOMBRE_ESPECIALIDAD"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.FRECUENCIA = DataUtil.ObjectToInt32(dr["FRECUENCIA"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.FLG_REQUISITO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REQUISITO"]));
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.ID_CAPACITACION_PERSONAL = DataUtil.ObjectToInt32(dr["ID_CAPACITACION_PERSONAL"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.XID_CAPACITACION_PERSONAL = CShrapEncryption.EncryptString(dr["ID_CAPACITACION_PERSONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.STR_FEC_CAPACITACION = DataUtil.DateToStrDMY(dr["FEC_CAPACITACION"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.STR_FEC_VIGENCIA_CAPACITACION = DataUtil.DateToStrDMY(dr["FEC_VIGENCIA_CAPACITACION"]);
                        o_T_GEND_PROGRAMA_ESPECIALIDAD.STR_FEC_ALERTA = DataUtil.DateToStrDMY(dr["FEC_ALERTA"]);
                        l_GEND_PROGRAMA_ESPECIALIDAD.Add(o_T_GEND_PROGRAMA_ESPECIALIDAD);
                    }

                    cn.Close();
                    return l_GEND_PROGRAMA_ESPECIALIDAD;
                }
            }
        }

    }
}
