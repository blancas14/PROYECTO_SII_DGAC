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
    public class T_GENM_EVALUACION_PER_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insert_evaluacion_pesonal(T_GENM_EVALUACION_PER o_Evaluacion, XElement xEleContenido)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PERSONAL.prd_insert_evaluacion_pesonal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Evaluacion_Per", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos del Documento*/
                    cmd.Parameters.Add("In_Id_Evaluacion_Per", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_EVALUACION_PER;
                    cmd.Parameters.Add("In_Id_Persona_Supervisada", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_PERSONA_SUPERVISADA;
                    cmd.Parameters.Add("In_Id_Supervisor", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_SUPERVISOR;
                    cmd.Parameters.Add("In_Id_Direccion_MTC_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_DIRECCION_MTC_RRHH;
                    cmd.Parameters.Add("In_Id_CT_RRHH", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_COORDINACION_TECNICA_RRHH;
                    cmd.Parameters.Add("In_Resumen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Evaluacion.RESUMEN;
                    cmd.Parameters.Add("In_Acciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Evaluacion.ACCIONES;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Evaluacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Evaluacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Evaluacion.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Finalizado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Evaluacion.FLG_FINALIZADO).ToString();
                    
                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Evaluacion_Per", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_EVALUACION_PER prd_get_datos_personal(T_GENM_EVALUACION_PER o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PERSONAL.prd_get_datos_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Supervisor", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_SUPERVISOR;
                    cmd.Parameters.Add("Out_Cur_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Direccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dependencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_EVALUACION_PER o_Datos_Eval = new T_GENM_EVALUACION_PER();

                    List<T_GENM_PERSONA_NATURAL> l_Persona = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        l_Persona.Add(o_Persona);
                    }
                    o_Datos_Eval.l_T_GENM_PERSONA_NATURAL = l_Persona;

                    List<T_GENM_DIRECCION_MTC> l_Direccion = new List<T_GENM_DIRECCION_MTC>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_Direccion = new T_GENM_DIRECCION_MTC();
                        o_Direccion.ID_DIRECCION_MTC = DataUtil.ObjectToIntTryParse(dr["ID_DIRECCION_MTC"]);
                        o_Direccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Direccion.Add(o_Direccion);
                    }
                    o_Datos_Eval.l_T_GENM_DIRECCION_MTC = l_Direccion;

                    List<T_GENM_COORDINACION_TECNICA> l_CT = new List<T_GENM_COORDINACION_TECNICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_CT = new T_GENM_COORDINACION_TECNICA();
                        o_CT.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_CT.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_CT.Add(o_CT);
                    }
                    o_Datos_Eval.l_T_GENM_COORDINACION_TECNICA = l_CT;

                    List<T_GENM_PERSONA_NATURAL> l_Persona_Supervisada = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_Persona.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey) + '^' + CShrapEncryption.EncryptString(dr["ID_ORGANIGRAMA_PER"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Persona_Supervisada.Add(o_Persona);
                    }
                    o_Datos_Eval.l_T_GENM_PERSONA_SUPERVISADA = l_Persona_Supervisada;

                    List<T_GENM_ORGANIGRAMA_PER> l_Organigrama = new List<T_GENM_ORGANIGRAMA_PER>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_ORGANIGRAMA_PER o_Organigrama = new T_GENM_ORGANIGRAMA_PER();
                        o_Organigrama.DEPENDENCIA = DataUtil.ObjectToStringTryParse(dr["DESC_DIRECCION"]);
                        o_Organigrama.XID_ORGANIGRAMA_PER = CShrapEncryption.EncryptString(dr["ID_ORGANIGRAMA_PER"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Organigrama.Add(o_Organigrama);
                    }
                    o_Datos_Eval.l_T_GENM_ORGANIGRAMA_PER = l_Organigrama;

                    o_Datos_Eval.FLG_DEPENDENCIA = o_Datos_Eval.l_T_GENM_ORGANIGRAMA_PER.Count() > 1 ? true : false;

                    cn.Close();

                    return o_Datos_Eval;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_trabajador(string Id_Dependencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PERSONAL.prd_get_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Organigrama_Per", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Dependencia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_NATURAL> l_T_Genm_Persona = new List<T_GENM_PERSONA_NATURAL>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_Persona.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey) + '^' + CShrapEncryption.EncryptString(dr["ID_ORGANIGRAMA_PER"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Persona.Add(o_Persona);
                    }

                    cn.Close();
                    return l_T_Genm_Persona;
                }
            }
        }

    }
}
