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
    public class T_GENM_OFICIO_INSPECCION_PS_DA : BaseConexion
    {
        public T_GENM_OFICIO_INSPECCION_PS prd_det_oficio_ps(T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_det_oficio_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Oficio_PS.XID_OFICIO_INSPECCION_PS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_INSPECCION_PS Oficio_PS = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Oficio_PS = new T_GENM_OFICIO_INSPECCION_PS();
                        Oficio_PS.XID_OFICIO_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        Oficio_PS.XID_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        Oficio_PS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        Oficio_PS.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        Oficio_PS.ID_CARGO = DataUtil.ObjectToIntTryParse(dr["ID_CARGO"]);
                        Oficio_PS.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        Oficio_PS.NUMERO_OFICIO = DataUtil.ObjectToIntTryParse(dr["NUMERO_OFICIO"]);
                        Oficio_PS.SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["SIGLAS_OFICIO"]);
                        Oficio_PS.FECHA_OFICIO = DataUtil.ObjectToDateTime(dr["FECHA_OFICIO"]);
                        Oficio_PS.ID_ACRONIMO = DataUtil.ObjectToIntTryParse(dr["ID_ACRONIMO"]);
                        Oficio_PS.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        Oficio_PS.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        Oficio_PS.OBS_CUERPO = DataUtil.ObjectToStringTryParse(dr["OBS_CUERPO"]);
                        Oficio_PS.OBS_PRUEBA = DataUtil.ObjectToStringTryParse(dr["OBS_PRUEBA"]);
                        Oficio_PS.OBS_ACCION = DataUtil.ObjectToStringTryParse(dr["OBS_ACCION"]);
                    }

                    cn.Close();

                    return Oficio_PS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_oficio_ps(T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_oficio_ps", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_PS", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Oficio_PS.XID_INSPECCION_PS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_INSPECTOR);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_CARGO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.SIGLAS_OFICIO).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_Oficio_PS.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_ACRONIMO);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.DIRECCION);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Obs_Cuerpo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.OBS_CUERPO);
                    cmd.Parameters.Add("In_Obs_Prueba", OracleDbType.Clob, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.OBS_PRUEBA);
                    cmd.Parameters.Add("In_Obs_Accion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.OBS_ACCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Oficio_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Oficio_PS.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Oficio_PS", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_update_oficio_ps(T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_update_oficio_ps", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Oficio_PS.XID_OFICIO_INSPECCION_PS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_INSPECTOR);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_CARGO);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.SIGLAS_OFICIO);
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_Oficio_PS.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_ACRONIMO);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.DIRECCION);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Oficio_PS.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Obs_Cuerpo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.OBS_CUERPO);
                    cmd.Parameters.Add("In_Obs_Prueba", OracleDbType.Clob, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.OBS_PRUEBA);
                    cmd.Parameters.Add("In_Obs_Accion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Oficio_PS.OBS_ACCION);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Oficio_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Oficio_PS.FEC_ACT;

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

        public List<T_GENM_OFICIO_INSPECCION_PS> prd_det_oficio_insp_ps(string Id_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_det_oficio_insp_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Inspeccion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_OFICIO_INSPECCION_PS> l_Oficio_PS = new List<T_GENM_OFICIO_INSPECCION_PS>();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION_PS Oficio_PS = new T_GENM_OFICIO_INSPECCION_PS();
                        Oficio_PS.XID_OFICIO_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        Oficio_PS.XID_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);                                               
                        Oficio_PS.SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["SIGLAS_OFICIO"]);
                        Oficio_PS.XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]);
                        Oficio_PS.NOMBRE_REPRESENTANTE = DataUtil.ObjectToStringTryParse(dr["NOMBRE_REPRESENTANTE"]);
                        l_Oficio_PS.Add(Oficio_PS);
                    }

                    cn.Close();

                    return l_Oficio_PS;
                }
            }
        }
        public T_GENM_OFICIO_INSPECCION_PS prd_rpt_oficio_ps(string Id_Oficio_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_rpt_oficio_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Oficio_PS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_INSPECCION_PS Oficio_PS = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Oficio_PS = new T_GENM_OFICIO_INSPECCION_PS();
                        Oficio_PS.XID_OFICIO_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        Oficio_PS.XID_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        Oficio_PS.ID_OFICIO_INSPECCION_PS = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION_PS"]);
                        Oficio_PS.ID_INSPECCION_PS = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_PS"]);
                        Oficio_PS.SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["SIGLAS"]);
                        Oficio_PS.XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]);
                        Oficio_PS.DESC_ACRONIMO = DataUtil.ObjectToStringTryParse(dr["DESC_ACRONIMO"]);
                        Oficio_PS.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        Oficio_PS.DESC_CARGO_CONTACTO = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO_CONTACTO"]);
                        Oficio_PS.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        Oficio_PS.DESC_ANIO_PS = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO_PS"]);
                        Oficio_PS.DESC_DECENIO = DataUtil.ObjectToStringTryParse(dr["DESC_DECENIO"]);
                        Oficio_PS.NOMBRE_REPRESENTANTE = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO_CONTACTO"]);
                        Oficio_PS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        Oficio_PS.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        Oficio_PS.DESC_CARGO_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO_INSPECTOR"]);
                        Oficio_PS.OBS_CUERPO = DataUtil.ObjectToStringTryParse(dr["OBS_CUERPO"]);
                        Oficio_PS.OBS_PRUEBA = DataUtil.ObjectToStringTryParse(dr["OBS_PRUEBA"]);
                        Oficio_PS.OBS_ACCION = DataUtil.ObjectToStringTryParse(dr["OBS_ACCION"]);
                    }

                    cn.Close();

                    return Oficio_PS;
                }
            }
        }
        public List<T_GENM_OFICIO_INSPECCION_PS> prd_get_contacto_oficio(string Id_Oficio_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_contacto_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Oficio_PS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_OFICIO_INSPECCION_PS> l_Oficio_PS = new List<T_GENM_OFICIO_INSPECCION_PS>();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION_PS Oficio_PS = new T_GENM_OFICIO_INSPECCION_PS();
                        Oficio_PS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        Oficio_PS.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        Oficio_PS.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        Oficio_PS.NOMBRE_REPRESENTANTE = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        Oficio_PS.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        Oficio_PS.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANIO"]);
                        Oficio_PS.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_Oficio_PS.Add(Oficio_PS);
                    }

                    cn.Close();

                    return l_Oficio_PS;
                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION_PS> prd_sel_oficio_ps(int Id_Persona_Juridica, int Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_sel_oficio_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Anio;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_OFICIO_INSPECCION_PS> l_Oficio_PS = new List<T_GENM_OFICIO_INSPECCION_PS>();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION_PS Oficio_PS = new T_GENM_OFICIO_INSPECCION_PS();
                        Oficio_PS.ID_OFICIO_INSPECCION_PS = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION_PS"]);
                        Oficio_PS.SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["SIGLAS"]);
                        Oficio_PS.XID_OFICIO_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        l_Oficio_PS.Add(Oficio_PS);
                    }

                    cn.Close();

                    return l_Oficio_PS;
                }
            }
        }


    }
}
