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
    public class T_GENM_PROGRAMACION_MEDICO_DA : BaseConexion
    {
        public T_GENM_PROGRAMACION_MEDICO prd_select_programacion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_select_programacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PLAN_MEDICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_MES);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Programacion.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Programacion.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Programacion.XID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Programacion.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Programacion.CANTIDAD_APROBADA = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());

                    List<T_GENM_PROGRAMACION_MEDICO> l_Actividades = new List<T_GENM_PROGRAMACION_MEDICO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_MEDICO o_Actividad = new T_GENM_PROGRAMACION_MEDICO();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToInt32(dr["ID_AERODROMO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_ANUAL_MEDICO = DataUtil.ObjectToInt32(dr["ID_PLAN_ANUAL_MEDICO"]);
                        o_Actividad.ID_PLAN_MEDICO = Convert.ToInt32(dr["ID_PLAN_MEDICO"]);
                        o_Actividad.ID_PROGRAMACION_MEDICO = Convert.ToInt32(dr["ID_PROGRAMACION_MEDICO"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_MEDICO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.DESC_EMPRESA = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_PROGRAMACION_MEDICO = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Actividad.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_PROGRAMACION_MEDICO;
                        o_Actividad.title = o_Actividad.DESC_EMPRESA + " - " + o_Actividad.DESC_TIPO_INSPECCION_MEDICO + " - " + o_Actividad.DESC_TIPO_ACTIVIDAD;

                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION_MEDICO == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";                        
                        l_Actividades.Add(o_Actividad);
                    }

                    o_Programacion.l_T_Genm_Programacion_Medico = l_Actividades;

                    cn.Close();
                    return o_Programacion;
                }
            }
        }

        public T_GENM_PROGRAMACION_MEDICO prd_sel_det_programacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_sel_det_programacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PROGRAMACION_MEDICO o_Actividad = new T_GENM_PROGRAMACION_MEDICO();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Actividad.ID_TIPO_ACTIVIDAD_DS = 881;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Actividad.l_T_Mae_Tipo_Lugar = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Actividad.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Actividad.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Actividad.T_GENM_DEPARTAMENTO = Departamentos;

                    cn.Close();
                    return o_Actividad;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_inspeccion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_orden_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PLAN_MEDICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Programacion.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Programacion.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Programacion.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Programacion.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Programacion.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Programacion.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_TIPO_INSPECCION_MEDICO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_REG;
                    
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

        public T_GENM_PROGRAMACION_MEDICO prd_get_programacion(string XID_PROGRAMACION_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_programacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PROGRAMACION_MEDICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PROGRAMACION_MEDICO o_Actividad = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Actividad = new T_GENM_PROGRAMACION_MEDICO();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_MEDICO = Convert.ToInt32(dr["ID_PLAN_MEDICO"]);
                        o_Actividad.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Actividad.ID_PROGRAMACION_MEDICO = Convert.ToInt32(dr["ID_PROGRAMACION_MEDICO"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.DESC_EMPRESA = dr["RAZON_SOCIAL"].ToString().Trim().ToUpper();
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Actividad.NOMBRE_MEDICO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.DESC_ESTADO_ACTIVIDAD = dr["DESC_ESTADO_ACTIVIDAD"].ToString();
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.DESC_TIPO_LUGAR_DS = DataUtil.ObjectToString(dr["DESC_TIPO_LUGAR_DS"]);
                        o_Actividad.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));
                        o_Actividad.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_Actividad.DESC_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.MOTIVO = DataUtil.ObjectToString(dr["MOTIVO"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        switch (o_Actividad.ID_TIPO_LUGAR_DS)
                        {
                            case 883: o_Actividad.DESC_LUGAR = dr["DESC_AERODROMO"].ToString(); break;
                            case 901: o_Actividad.DESC_LUGAR = dr["DESC_HELIPUERTO"].ToString(); break;
                            case 902: o_Actividad.DESC_LUGAR = dr["DESC_DISTRITO"].ToString(); break;
                            //case 921: o_Actividad.DESC_LUGAR = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim(); break;
                            default: o_Actividad.DESC_LUGAR = ""; break;
                        }
                        o_Actividad.XID_PROGRAMACION_MEDICO = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToInt32(dr["ID_HABILITACION"]);                        
                    }

                    cn.Close();
                    return o_Actividad;
                }
            }
        }

        public Dictionary<string, object> prd_edita_programacion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_edita_programacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Programacion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Programacion.XID_PROGRAMACION_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_ESTADO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StringObjectToDateTime(o_Programacion.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StringObjectToDateTime(o_Programacion.XFECHA_FIN);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Programacion.MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Programacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Programacion.FEC_ACT;
                    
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

    }
}
