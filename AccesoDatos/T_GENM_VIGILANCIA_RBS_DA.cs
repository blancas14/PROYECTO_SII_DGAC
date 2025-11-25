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
using UtilesWeb;
using UtilFactoria;
using System.Xml.Linq;

namespace AccesoDatos 
{
    public class T_GENM_VIGILANCIA_RBS_DA : BaseConexion
    {
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_rbs()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_listar_empresa_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Juridica.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Persona_Juridica.Add(o_Persona_Juridica);
                    }

                    cn.Close();
                    return l_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_listar_ct_rbs()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_listar_ct_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_CT = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_CT = new T_GENM_COORDINACION_TECNICA();
                        o_CT.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_CT.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_CT.Add(o_CT);
                    }

                    cn.Close();
                    return l_CT;
                }
            }
        }

        public List<T_GENM_VIGILANCIA_RBS> prd_pag_vigilancia_rbs(int Id_CT, int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_pag_vigilancia_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VIGILANCIA_RBS> SucesoNO = new List<T_GENM_VIGILANCIA_RBS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();
                        o_RBS.XID_VIGILANCIA_RBS = CShrapEncryption.EncryptString(dr["ID_VIGILANCIA_RBS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_RBS.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_RBS.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        o_RBS.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_RBS.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_RBS.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_RBS.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        SucesoNO.Add(o_RBS);
                    }

                    cn.Close();
                    return SucesoNO;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_rbs(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_inserta_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_ANO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Otro_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_RBS.XID_INSPECTOR_OTRO;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_RBS.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_RBS.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Nro_Certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.NRO_CERTIFICADO);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.DIRECCION);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.TELEFONO);
                    cmd.Parameters.Add("In_Nombre_Responsable", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.NOMBRE_RESPONSABLE);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.OBSERVACION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_RBS.FEC_REG;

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

        public Dictionary<string, object> prd_update_rbs(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_update_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_VIGILANCIA_RBS;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_ANO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Otro_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_RBS.XID_INSPECTOR_OTRO;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_RBS.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_RBS.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Nro_Certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.NRO_CERTIFICADO);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.DIRECCION);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.TELEFONO);
                    cmd.Parameters.Add("In_Nombre_Responsable", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.NOMBRE_RESPONSABLE);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_RBS.OBSERVACION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_RBS.FEC_ACT;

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

        public T_GENM_VIGILANCIA_RBS prd_get_datos_rbs(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_datos_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Datos.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        //o_Datos.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Datos.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Datos.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Datos.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Datos.FECHA_INICIO = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_INICIO"]);
                        o_Datos.FECHA_FIN = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_FIN"]);
                        o_Datos.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Datos.TELEFONO = DataUtil.ObjectToStringTryParse(dr["TELEFONO"]);
                        o_Datos.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        o_Datos.NOMBRE_RESPONSABLE = DataUtil.ObjectToStringTryParse(dr["NOMBRE_RESPONSABLE"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);                        
                    }

                    List<string> l_Inspectores = new List<string>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Inspectores.Add(DataUtil.ObjectToStringTryParse(dr["ID_INSPECTOR"]));
                    }
                    o_Datos.l_ID_INSPECTOR_OTRO = l_Inspectores;

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public T_GENM_VIGILANCIA_RBS prd_get_cumplimiento_lv(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_cumplimiento_lv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Implementacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Cumple", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cumplimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_RESULT_IMPL_IDR_RBS> l_Implementacion = new List<T_GENM_RESULT_IMPL_IDR_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESULT_IMPL_IDR_RBS o_Data = new T_GENM_RESULT_IMPL_IDR_RBS();
                        o_Data.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_Data.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_Data.No_aplicable_IdR = DataUtil.ObjectToIntTryParse(dr["No_aplicable_IdR"]);
                        o_Data.Implementado_IdR = DataUtil.ObjectToIntTryParse(dr["Implementado_IdR"]);
                        o_Data.No_implementado_1 = DataUtil.ObjectToIntTryParse(dr["No_implementado_1"]);
                        o_Data.No_implementado_2 = DataUtil.ObjectToIntTryParse(dr["No_implementado_2"]);
                        o_Data.No_implementado_3 = DataUtil.ObjectToIntTryParse(dr["No_implementado_3"]);
                        o_Data.No_implementado_4 = DataUtil.ObjectToIntTryParse(dr["No_implementado_4"]);
                        o_Data.No_implementado_5 = DataUtil.ObjectToIntTryParse(dr["No_implementado_5"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["Total_Fila"]);
                        o_Data.Ratio = DataUtil.ObjectToStringTryParse(dr["Ratio"]);
                        o_Data.Condicion = DataUtil.ObjectToStringTryParse(dr["Condicion"]);                        
                        l_Implementacion.Add(o_Data);
                    }
                    o_Datos.l_T_Genm_Result_Impl_Idr_RBS = l_Implementacion;

                    List<T_GENM_RESULT_EST_REQ_RBS> l_Resultado = new List<T_GENM_RESULT_EST_REQ_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_RESULT_EST_REQ_RBS o_Data = new T_GENM_RESULT_EST_REQ_RBS();
                        o_Data.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_Data.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_Data.Satisfactorio = DataUtil.ObjectToIntTryParse(dr["Satisfactorio"]);
                        o_Data.No_Satisfactorio = DataUtil.ObjectToIntTryParse(dr["No_Satisfactorio"]);
                        o_Data.No_Aplicable = DataUtil.ObjectToIntTryParse(dr["No_Aplicable"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["Total_Fila"]);
                        o_Data.Nivel_Cumplimiento = DataUtil.ObjectToStringTryParse(dr["Nivel_Cumplimiento"]);
                        o_Data.Condicion = DataUtil.ObjectToStringTryParse(dr["Condicion"]);
                        l_Resultado.Add(o_Data);
                    }
                    o_Datos.l_T_Genm_Result_Est_Req_RBS = l_Resultado;

                    List<T_MAE_RESULTADO_LISTA_DSA> l_Cumplimiento = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_RESULTADO_LISTA_DSA o_Data = new T_MAE_RESULTADO_LISTA_DSA();
                        o_Data.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Cumplimiento.Add(o_Data);
                    }
                    o_Datos.l_T_Mae_Resultado_Lista_DSA = l_Cumplimiento;

                    List<T_MAE_ESTADO_RBS> l_Estado = new List<T_MAE_ESTADO_RBS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_ESTADO_RBS o_Data = new T_MAE_ESTADO_RBS();
                        o_Data.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RBS"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Estado.Add(o_Data);
                    }
                    o_Datos.l_T_Mae_Estado_RBS = l_Estado;

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public bool prd_update_tipo_result_rbs(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_update_tipo_result_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Condicion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_RBS.CONDICION);
                    cmd.Parameters.Add("In_Condicion_Porcentual", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_RBS.CONDICION_PORCENTUAL);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_RBS.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    bool flg = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    return flg;


                }
            }

        }

        public T_GENM_VIGILANCIA_RBS prd_get_resultado_sms(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_resultado_sms", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_SMS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();
                    o_Datos.o_T_Genm_Result_SMS_RBS = new T_GENM_RESULT_SMS_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GEND_LISTA_TIPO_ORI_SMS> l_Tipo_Orientacion = new List<T_GEND_LISTA_TIPO_ORI_SMS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_LISTA_TIPO_ORI_SMS o_Data = new T_GEND_LISTA_TIPO_ORI_SMS();
                        o_Data.ID_TIPO_ORIENTACION_LV = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ORIENTACION_LV"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        l_Tipo_Orientacion.Add(o_Data);
                    }
                    o_Datos.l_T_Gend_Lista_Tipo_Ori_SMS = l_Tipo_Orientacion;

                    T_GENM_RESULT_SMS_RBS l_Resultado_SMS = new T_GENM_RESULT_SMS_RBS();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_Datos.o_T_Genm_Result_SMS_RBS.ID_RESULT_SMS_RBS = DataUtil.ObjectToIntTryParse(dr["ID_RESULT_SMS_RBS"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(dr["ID_VIGILANCIA_RBS"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.TOTAL_PREGUNTAS = DataUtil.ObjectToIntTryParse(dr["TOTAL_PREGUNTAS"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.TOTAL_PESO = DataUtil.ObjectToStringTryParse(dr["TOTAL_PESO"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.TOTAL_PUNTAJE = DataUtil.ObjectToStringTryParse(dr["TOTAL_PUNTAJE"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.MEDIA_PONDERADA = DataUtil.ObjectToStringTryParse(dr["MEDIA_PONDERADA"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.PUNTUACION = DataUtil.ObjectToStringTryParse(dr["PUNTUACION"]);
                        o_Datos.o_T_Genm_Result_SMS_RBS.CONDICION = DataUtil.ObjectToStringTryParse(dr["CONDICION"]);
                    }
                    

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public bool prd_update_resultado_sms(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_update_resultado_sms", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_RBS.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    bool flg = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    return flg;


                }
            }

        }

        public T_GENM_VIGILANCIA_RBS prd_grafico_constantacion_rbs(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_grafico_constantacion_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Peligro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Peligro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ESTADO_RBS> l_Estado = new List<T_MAE_ESTADO_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_RBS o_Data = new T_MAE_ESTADO_RBS();
                        o_Data.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RBS"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        l_Estado.Add(o_Data);
                    }
                    o_Datos.l_T_Mae_Estado_RBS = l_Estado;

                    List<T_GENM_PELIGRO_RBS> l_Peligro = new List<T_GENM_PELIGRO_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PELIGRO_RBS o_Data = new T_GENM_PELIGRO_RBS();
                        o_Data.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Data.TEXTO = DataUtil.ObjectToStringTryParse(dr["TEXTO"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        l_Peligro.Add(o_Data);
                    }
                    o_Datos.l_T_GENM_PELIGRO_RBS = l_Peligro;

                    List<T_MAE_TIPO_PELIGRO_RBS> l_Tipo_Peligro = new List<T_MAE_TIPO_PELIGRO_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_PELIGRO_RBS o_Data = new T_MAE_TIPO_PELIGRO_RBS();
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        l_Tipo_Peligro.Add(o_Data);
                    }
                    o_Datos.l_T_MAE_TIPO_PELIGRO_RBS = l_Tipo_Peligro;

                    cn.Close();
                    return o_Datos;

                }
            }
        }
        public T_GENM_VIGILANCIA_RBS prd_grafico_general_rbs(T_GENM_VIGILANCIA_RBS objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_grafico_general_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_ANOS).Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Empresa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_EMPRESAS).Equals(string.Empty) ? "0" : objData.XID_EMPRESAS;
                    cmd.Parameters.Add("In_Id_Estado_Rbs", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_ESTADO_RBS).Equals(string.Empty) ? "0" : objData.XID_ESTADO_RBS;
                    cmd.Parameters.Add("In_Id_Peligro_Rbs", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_PELIGRO_RBS).Equals(string.Empty) ? "0" : objData.XID_PELIGRO_RBS;
                    cmd.Parameters.Add("In_Id_Tipo_Peligro_Rbs", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_TIPO_PELIGRO_RBS).Equals(string.Empty) ? "0" : objData.XID_TIPO_PELIGRO_RBS;
                    cmd.Parameters.Add("Out_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Peligro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Peligro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ESTADO_RBS> l_Estado = new List<T_MAE_ESTADO_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_RBS o_Data = new T_MAE_ESTADO_RBS();
                        o_Data.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RBS"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        o_Data.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Data.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        l_Estado.Add(o_Data);
                    }
                    o_Datos.l_T_Mae_Estado_RBS = l_Estado;

                    List<T_GENM_PELIGRO_RBS> l_Peligro = new List<T_GENM_PELIGRO_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PELIGRO_RBS o_Data = new T_GENM_PELIGRO_RBS();
                        o_Data.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Data.TEXTO = DataUtil.ObjectToStringTryParse(dr["TEXTO"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        o_Data.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Data.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        l_Peligro.Add(o_Data);
                    }
                    o_Datos.l_T_GENM_PELIGRO_RBS = l_Peligro;

                    List<T_MAE_TIPO_PELIGRO_RBS> l_Tipo_Peligro = new List<T_MAE_TIPO_PELIGRO_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_PELIGRO_RBS o_Data = new T_MAE_TIPO_PELIGRO_RBS();
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        o_Data.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        o_Data.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Data.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        l_Tipo_Peligro.Add(o_Data);
                    }
                    o_Datos.l_T_MAE_TIPO_PELIGRO_RBS = l_Tipo_Peligro;



                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public T_GENM_VIGILANCIA_RBS prd_get_filtro_rbs(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_filtro_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Peligro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Peligro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ESTADO_RBS> l_Estado = new List<T_MAE_ESTADO_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_RBS o_Estado = new T_MAE_ESTADO_RBS();
                        o_Estado.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RBS"]);
                        o_Estado.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado.Add(o_Estado);
                    }
                    o_Datos.l_T_Mae_Estado_RBS = l_Estado;

                    List<T_GENM_PELIGRO_RBS> l_Peligro = new List<T_GENM_PELIGRO_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PELIGRO_RBS o_Peligro = new T_GENM_PELIGRO_RBS();
                        o_Peligro.ID_PELIGRO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_PELIGRO_RBS"]);
                        o_Peligro.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Peligro.TEXTO = DataUtil.ObjectToStringTryParse(dr["TEXTO"]);
                        l_Peligro.Add(o_Peligro);
                    }
                    o_Datos.l_T_GENM_PELIGRO_RBS = l_Peligro;

                    List<T_MAE_TIPO_PELIGRO_RBS> l_Tipo_Peligro = new List<T_MAE_TIPO_PELIGRO_RBS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_PELIGRO_RBS o_Peligro = new T_MAE_TIPO_PELIGRO_RBS();
                        o_Peligro.ID_TIPO_PELIGRO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PELIGRO_RBS"]);
                        o_Peligro.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Peligro.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Peligro.Add(o_Peligro);
                    }
                    o_Datos.l_T_MAE_TIPO_PELIGRO_RBS = l_Tipo_Peligro;                                      

                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Empresa.NUMERO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        l_Empresa.Add(o_Empresa);
                    }
                    o_Datos.l_T_Genm_Persona_Juridica = l_Empresa;

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        l_Ano.Add(o_Ano);
                    }
                    o_Datos.l_T_Mae_Ano = l_Ano;

                    cn.Close();
                    return o_Datos;

                }
            }
        }

        public Dictionary<string, object> prd_insertar_programa_base_oma(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_insertar_programa_base_oma", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_VIGILANCIA_RBS;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_ANO;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_MES;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_RBS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_RBS.FEC_REG;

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
