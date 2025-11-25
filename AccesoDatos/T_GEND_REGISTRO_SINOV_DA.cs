using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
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
    public class T_GEND_REGISTRO_SINOV_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_data_sinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_inserta_data_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_SINOV_DGAC;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Datos.OBSERVACION);
                    cmd.Parameters.Add("In_Flg_Respuesta", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Datos.FLG_RESPUESTA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Datos.FEC_REG;
                    cmd.Parameters.Add("In_login_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Datos.LOGIN_I);
                    cmd.Parameters.Add("In_Id_Usuario_F", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_USUARIO_F;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("numero", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("correo", cmd.Parameters[3].Value.ToString().Trim());


                    return result;
                }
            }
        }

        public T_GENM_SINOV_DGAC prd_select_data_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_select_data_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_SINOV_DGAC);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Datos.FLG_RESPUESTA = true;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Datos.o_T_GEND_REGISTRO_SINOV = new T_GEND_REGISTRO_SINOV();
                        o_Datos.o_T_GEND_REGISTRO_SINOV.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.FLG_RESPUESTA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPUESTA"].ToString().Trim()));
                    }

                    o_Datos.ID_USUARIO_INSPECTOR = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public T_GEND_REGISTRO_SINOV prd_get_data_total_sinov(int Id_Sinov)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_data_total_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Sinov;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Envio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_REGISTRO_SINOV o_Datos = new T_GEND_REGISTRO_SINOV();

                    List<T_GEND_REGISTRO_SINOV> l_Datos = new List<T_GEND_REGISTRO_SINOV>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_REGISTRO_SINOV o_Data = new T_GEND_REGISTRO_SINOV();
                        o_Data.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Data.FLG_RESPUESTA = DataUtil.ObjectStringToBoolean(dr["FLG_RESPUESTA"]);
                        o_Data.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                        o_Data.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Data.DESC_CT = DataUtil.ObjectToStringTryParse(dr["DESC_CT"]);
                        l_Datos.Add(o_Data);
                    }
                    o_Datos.l_T_GEND_REGISTRO_SINOV = l_Datos;

                    List<T_GENM_COORDINACION_TECNICA> l_CT = new List<T_GENM_COORDINACION_TECNICA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Data = new T_GENM_COORDINACION_TECNICA();
                        o_Data.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_CT.Add(o_Data);
                    }
                    o_Datos.l_T_GENM_COORDINACION_TECNICA = l_CT;

                    List<T_GEND_ENVIOS_SINOV> l_Envios = new List<T_GEND_ENVIOS_SINOV>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_ENVIOS_SINOV o_Data = new T_GEND_ENVIOS_SINOV();
                        o_Data.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        l_Envios.Add(o_Data);
                    }
                    o_Datos.l_T_GEND_ENVIOS_SINOV = l_Envios;

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public List<T_GEND_REGISTRO_SINOV> prd_get_observacion_sinov(int Id_Codigo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_observacion_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Codigo);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GEND_REGISTRO_SINOV> l_Datos = new List<T_GEND_REGISTRO_SINOV>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_REGISTRO_SINOV o_Data = new T_GEND_REGISTRO_SINOV();
                        o_Data.ID_REGISTRO_SINOV = DataUtil.ObjectToIntTryParse(dr["ID_REGISTRO_SINOV"]);
                        o_Data.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Data.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        l_Datos.Add(o_Data);
                    }
                    cn.Close();
                    return l_Datos;

                }
            }
        }
        public List<T_GENM_SINOV_DGAC> prd_lista_data_sinov()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_lista_data_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_SINOV_DGAC> l_Datos = new List<T_GENM_SINOV_DGAC>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SINOV_DGAC o_Datos = new T_GENM_SINOV_DGAC();
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;

                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_inspector_sinov(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_inspector_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ct", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_DET_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_TGENM_TIPO_INSPECTOR_EMP_DS.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        l_GENM_DET_TIPO_INSPECTOR_EMP_DS.Add(o_TGENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();
                    return l_GENM_DET_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }

        public Dictionary<string, object> prd_derivar_data_sinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_derivar_data_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_SINOV_DGAC;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Obs_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Datos.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Datos.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_USUARIO_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_PERFIL;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("numero", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("correo", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_finalizar_data_sinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_finalizar_data_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_SINOV_DGAC;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Flg_Registro", OracleDbType.Char, ParameterDirection.Input).Value = o_Datos.FLG_REGISTRO;
                    cmd.Parameters.Add("In_Flg_Plan_Accion", OracleDbType.Char, ParameterDirection.Input).Value = o_Datos.FLG_PLAN_ACCION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.CORREO_DESTINATARIO;
                    cmd.Parameters.Add("In_Obs_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Datos.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Taxonomia_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_TAXONOMIA_SUCESO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Datos.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Datos.FEC_REG;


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

        public int prd_get_usuario_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_usuario_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_SINOV_DGAC);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_COORDINACION_TECNICA);                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    int Id_Usuario = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString().Trim());

                    cn.Close();
                    return Id_Usuario;

                }
            }
        }

        public bool prd_actualiza_recepcion_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_actualiza_recepcion_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_SINOV_DGAC;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.ID_COORDINACION_TECNICA;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    bool flg = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    

                    return flg;
                }
            }
        }

        public T_GENM_SINOV_DGAC prd_get_data_sinov(T_GENM_SINOV_DGAC o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_data_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Situacion", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_SINOV_DGAC);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Datos.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Sinov", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Datos.FLG_RESPUESTA = true;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Datos.o_T_GEND_REGISTRO_SINOV = new T_GEND_REGISTRO_SINOV();
                        o_Datos.o_T_GEND_REGISTRO_SINOV.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.FLG_RESPUESTA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPUESTA"].ToString().Trim()));
                        o_Datos.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(dr["OBS_ADICIONAL"]);
                        o_Datos.FLG_PLAN_ACCION = DataUtil.ObjectToStringTryParse(dr["FLG_PLAN_ACCION"]);
                        o_Datos.FLG_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FLG_REGISTRO"]);
                        o_Datos.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Datos.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                    }

                    List<string> l_Taxonomia = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Taxonomia.Add(DataUtil.ObjectToStringTryParse(dr["ID_TAXONOMIA_SUCESO"]));
                    }
                    o_Datos.l_ID_TAXONOMIA_SUCESO = l_Taxonomia;

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_Datos.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.DESC_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["DESC_NOTIFICADOR"]);
                        o_Datos.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Datos.HORA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORA_OCURRENCIA"]);
                        o_Datos.DESC_FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_HORA"]);
                        o_Datos.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Datos.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                    }

                    o_Datos.FLG_SITUACION = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_otro_inspector_sinov(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_otro_inspector_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> T_GENM_USUARIOS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_USUARIO = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.NOMBRE_INSPECTOR = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_USUARIO.DESC_HABILITACION = dr["DESC_HABILITACION"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }
    }
}
