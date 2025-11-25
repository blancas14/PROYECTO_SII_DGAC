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
    public class T_GENM_PV_AUTOR_EVALUACION_DA : BaseConexion
    {
        public List<T_GENM_PV_AUTOR_EVALUACION> Prd_Pagina_Autor_Evaluacion(string Id_PvAreaEvaluacion, string Str_Usuario, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_PAG_AUTOR_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Area_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(Id_PvAreaEvaluacion).Length==0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(Id_PvAreaEvaluacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Usuario.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_PV_AUTOR_EVALUACION = new List<T_GENM_PV_AUTOR_EVALUACION>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION = new T_GENM_PV_AUTOR_EVALUACION();
                        o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AUTOR_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_AUTOR_EVALUACION.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_AUTOR_EVALUACION.AREA_EVALUACION = dr["AREA_EVALUACION"].ToString().Trim();
                        o_GENM_PV_AUTOR_EVALUACION.LOGIN = dr["LOGIN"].ToString().Trim();
                        o_GENM_PV_AUTOR_EVALUACION.NOMBRE_EVALUADOR = dr["NOMBRE_EVALUADOR"].ToString().Trim();
                        o_GENM_PV_AUTOR_EVALUACION.FEC_REG = Convert.ToDateTime(dr["FEC_ASIGNACION"]) ;
                        o_GENM_PV_AUTOR_EVALUACION.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString()));
                        o_GENM_PV_AUTOR_EVALUACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_GENM_PV_AUTOR_EVALUACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_GENM_PV_AUTOR_EVALUACION.Add(o_GENM_PV_AUTOR_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_PV_AUTOR_EVALUACION;
                }
            }
        }

        public T_GENM_PV_AUTOR_EVALUACION Prd_Detalle_Autor_Evaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_AUTOR_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Autor_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION == null || DataUtil.NullString(o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_AUTOR_EVALUACION = new T_GENM_PV_AUTOR_EVALUACION();
                        o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AUTOR_EVALUACION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_AUTOR_EVALUACION.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_AUTOR_EVALUACION.AREA_EVALUACION = dr["AREA_EVALUACION"].ToString();
                        o_GENM_PV_AUTOR_EVALUACION.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_AUTOR_EVALUACION.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString()));
                        o_GENM_PV_AUTOR_EVALUACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }

                    cn.Close();
                    return o_GENM_PV_AUTOR_EVALUACION;
                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Autor_Evaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_INSERT_AUTOR_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Area_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_AUTOR_EVALUACION.XID_PV_AREA_EVALUACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_AUTOR_EVALUACION.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_AUTOR_EVALUACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_AUTOR_EVALUACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_AUTOR_EVALUACION.FEC_REG;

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

        public Dictionary<string, object> Prd_Actualiza_Autor_Evaluacion(T_GENM_PV_AUTOR_EVALUACION o_GENM_PV_AUTOR_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_UPDATE_AUTOR_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Autor_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_AUTOR_EVALUACION.XID_PV_AUTOR_EVALUACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_AUTOR_EVALUACION.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_AUTOR_EVALUACION.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_AUTOR_EVALUACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_AUTOR_EVALUACION.FEC_ACT;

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

        public List<T_GENM_PERSONA_NATURAL> Prd_Select_Colaborador(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_COLABORADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();           

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new List<T_GENM_PERSONA_NATURAL>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_T_GENM_PERSONA_NATURAL.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }
                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public T_GENM_TRABAJADOR Prd_Detalle_Colaborador(string XID_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_COLABORADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Colaborador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_USUARIO.Trim(),VariablesWeb.AuthKey));
    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    T_GENM_TRABAJADOR o_GENM_TRABAJADOR = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                        o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR.XID_USUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString(), VariablesWeb.AuthKey);             
                        o_GENM_TRABAJADOR.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_TRABAJADOR.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_GENM_TRABAJADOR.DIRECCION_MTC = dr["DIRECCION"].ToString();
                        o_GENM_TRABAJADOR.COORDINACION_TECNICA = dr["COORDINACION_TECNICA"].ToString();
                        o_GENM_TRABAJADOR.CARGO = dr["CARGO"].ToString();
                        o_GENM_TRABAJADOR.ESPECIALIDAD = dr["ESPECIALIDAD"].ToString();
                        o_GENM_TRABAJADOR.LOGIN = dr["LOGIN"].ToString().ToLower();
                    }
                    cn.Close();
                    return o_GENM_TRABAJADOR;
                }
            }
        }          
    }
}
