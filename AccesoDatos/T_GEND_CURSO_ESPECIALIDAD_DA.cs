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
    public partial class T_GEND_CURSO_ESPECIALIDAD_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_TEMARIO_CURSO(T_GEND_CURSO_ESPECIALIDAD o_TGEND_CURSO_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_TEMARIO_CURSO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DPrograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CURSO_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_CURSO_ESPECIALIDAD.DESCRIPCION);
                    cmd.Parameters.Add("In_Temario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_CURSO_ESPECIALIDAD.TEMARIO);
                    cmd.Parameters.Add("In_Id_COndicion_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CURSO_ESPECIALIDAD.XID_CONDICION_TEMA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Horas", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_CURSO_ESPECIALIDAD.FLG_HORAS).ToString();
                    cmd.Parameters.Add("In_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGEND_CURSO_ESPECIALIDAD.HORAS) ;
                    cmd.Parameters.Add("In_Minutos", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGEND_CURSO_ESPECIALIDAD.MINUTOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_CURSO_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CURSO_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CURSO_ESPECIALIDAD.FEC_REG;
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

        public Dictionary<string, object> PRD_UPDATE_TEMARIO_CURSO(T_GEND_CURSO_ESPECIALIDAD o_TGEND_CURSO_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_TEMARIO_CURSO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Curso_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_CURSO_ESPECIALIDAD.DESCRIPCION);
                    cmd.Parameters.Add("In_Temario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGEND_CURSO_ESPECIALIDAD.TEMARIO);
                    cmd.Parameters.Add("In_Id_COndicion_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CURSO_ESPECIALIDAD.XID_CONDICION_TEMA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Horas", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_CURSO_ESPECIALIDAD.FLG_HORAS).ToString();
                    cmd.Parameters.Add("In_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGEND_CURSO_ESPECIALIDAD.HORAS);
                    cmd.Parameters.Add("In_Minutos", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGEND_CURSO_ESPECIALIDAD.MINUTOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_CURSO_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CURSO_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CURSO_ESPECIALIDAD.FEC_REG;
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

        public Dictionary<string, object> PRD_DELETE_TEMA_CURSO(T_GEND_CURSO_ESPECIALIDAD o_TGEND_CURSO_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DELETE_TEMA_CURSO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Curso_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_CURSO_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_CURSO_ESPECIALIDAD.FEC_REG;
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

        public T_GEND_CURSO_ESPECIALIDAD PRD_MSELECT_TEMA_CURSO(string XID_CURSO_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_TEMA_CURSO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Curso_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_CURSO_ESPECIALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_CursoEspecialidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_CURSO_ESPECIALIDAD o_T_GEND_CURSO_ESPECIALIDAD = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GEND_CURSO_ESPECIALIDAD = new T_GEND_CURSO_ESPECIALIDAD();
                        o_T_GEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_CURSO_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_CURSO_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_DPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_CURSO_ESPECIALIDAD.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_T_GEND_CURSO_ESPECIALIDAD.TEMARIO = DataUtil.NullString(dr["TEMARIO"]);
                        o_T_GEND_CURSO_ESPECIALIDAD.XID_CONDICION_TEMA = CShrapEncryption.EncryptString(dr["ID_CONDICION_TEMA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_CURSO_ESPECIALIDAD.FLG_HORAS = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HORAS"].ToString().Trim()));
                        o_T_GEND_CURSO_ESPECIALIDAD.HORAS = DataUtil.ObjectToInt32(dr["HORAS"]);
                        o_T_GEND_CURSO_ESPECIALIDAD.MINUTOS = DataUtil.ObjectToInt32(dr["MINUTOS"]);
                    }

                    cn.Close();
                    return o_T_GEND_CURSO_ESPECIALIDAD;
                }
            }
        }

        public List<T_GEND_CURSO_ESPECIALIDAD> PRD_DETAIL_TEMARIO_CURSO(string XID_DPROGRAMA_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DETAIL_TEMARIO_CURSO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DPrograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DPROGRAMA_ESPECIALIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Temario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CURSO_ESPECIALIDAD> l_T_GEND_CURSO_ESPECIALIDAD = new List<T_GEND_CURSO_ESPECIALIDAD>();
                    T_GEND_CURSO_ESPECIALIDAD o_GEND_CURSO_ESPECIALIDAD = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_CURSO_ESPECIALIDAD = new T_GEND_CURSO_ESPECIALIDAD();
                        o_GEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_CURSO_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CURSO_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_DPROGRAMA_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CURSO_ESPECIALIDAD.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GEND_CURSO_ESPECIALIDAD.TEMARIO = DataUtil.NullString(dr["TEMARIO"]);
                        o_GEND_CURSO_ESPECIALIDAD.XID_CONDICION_TEMA = CShrapEncryption.EncryptString(dr["ID_CONDICION_TEMA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CURSO_ESPECIALIDAD.COLOR = DataUtil.NullString(dr["COLOR"]);
                        o_GEND_CURSO_ESPECIALIDAD.FLG_HORAS = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HORAS"].ToString().Trim()));
                        o_GEND_CURSO_ESPECIALIDAD.HORAS = DataUtil.ObjectToInt32(dr["HORAS"]);
                        o_GEND_CURSO_ESPECIALIDAD.MINUTOS = DataUtil.ObjectToInt32(dr["MINUTOS"]);
                        l_T_GEND_CURSO_ESPECIALIDAD.Add(o_GEND_CURSO_ESPECIALIDAD);
                    }

                    cn.Close();
                    return l_T_GEND_CURSO_ESPECIALIDAD;
                }
            }
        }
    }
}
