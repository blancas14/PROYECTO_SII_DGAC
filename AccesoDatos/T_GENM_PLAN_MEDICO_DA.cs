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
    public class T_GENM_PLAN_MEDICO_DA : BaseConexion
    {
        public List<T_GENM_PLAN_MEDICO> prd_pag_plan_medico(int Id_Coordinacion_Tecnica, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_pag_plan_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PLAN_MEDICO> l_T_Genm_Plan = new List<T_GENM_PLAN_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_MEDICO o_T_Genm_Plan_Prueba = new T_GENM_PLAN_MEDICO();
                        o_T_Genm_Plan_Prueba.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Prueba.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_T_Genm_Plan_Prueba.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_T_Genm_Plan_Prueba.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                        o_T_Genm_Plan_Prueba.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_Genm_Plan_Prueba.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_T_Genm_Plan.Add(o_T_Genm_Plan_Prueba);
                    }

                    cn.Close();
                    return l_T_Genm_Plan;
                }
            }
        }

        public T_GENM_PLAN_MEDICO prd_det_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_det_plan_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Plan_Medico.XID_PLAN_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_MEDICO Plan = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Plan = new T_GENM_PLAN_MEDICO();
                        Plan.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        Plan.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        Plan.ID_ESTADO_PLAN_MEDICO = Convert.ToInt32(dr["ID_ESTADO_PLAN_MEDICO"]);
                        Plan.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        Plan.XFECHA_LIMITE_MODIFICACION = DataUtil.ObjectToStringTryParse(dr["FECHA_LIMITE_MODIFICACION"]);
                        Plan.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return Plan;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_plan_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Medico.ID_ANO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Medico.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Medico.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Fecha_Limite_Modifi", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Plan_Medico.FECHA_LIMITE_MODIFICACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Plan_Medico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Plan_Medico.FEC_REG;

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
        public Dictionary<string, object> prd_update_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_update_plan_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Plan_Medico.XID_PLAN_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Medico.ID_ANO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Medico.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Medico.ID_ESTADO_PLAN_MEDICO);
                    cmd.Parameters.Add("In_Fecha_Limite_Modifi", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Plan_Medico.FECHA_LIMITE_MODIFICACION);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Plan_Medico.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Plan_Medico.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Plan_Medico.FLG_ESTADO).ToString();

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

        public T_GENM_PLAN_MEDICO prd_rpt_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_rpt_plan_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Plan_Medico.XID_PLAN_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_MEDICO Plan_Medico = new T_GENM_PLAN_MEDICO();

                    List<BEPlanMeses> l_GENM_PLAN_ANUAL_MEDICO = new List<BEPlanMeses>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEPlanMeses o_TGENM_PLAN_ANUAL_MEDICO = new BEPlanMeses();
                        o_TGENM_PLAN_ANUAL_MEDICO.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.ENERO_P = DataUtil.ObjectToIntTryParse(dr["ENERO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.ENERO_C = DataUtil.ObjectToIntTryParse(dr["ENERO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.FEBRERO_P = DataUtil.ObjectToIntTryParse(dr["FEBRERO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.FEBRERO_C = DataUtil.ObjectToIntTryParse(dr["FEBRERO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.MARZO_P = DataUtil.ObjectToIntTryParse(dr["MARZO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.MARZO_C = DataUtil.ObjectToIntTryParse(dr["MARZO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.ABRIL_P = DataUtil.ObjectToIntTryParse(dr["ABRIL_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.ABRIL_C = DataUtil.ObjectToIntTryParse(dr["ABRIL_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.MAYO_P = DataUtil.ObjectToIntTryParse(dr["MAYO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.MAYO_C = DataUtil.ObjectToIntTryParse(dr["MAYO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.JUNIO_P = DataUtil.ObjectToIntTryParse(dr["JUNIO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.JUNIO_C = DataUtil.ObjectToIntTryParse(dr["JUNIO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.JULIO_P = DataUtil.ObjectToIntTryParse(dr["JULIO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.JULIO_C = DataUtil.ObjectToIntTryParse(dr["JULIO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.AGOSTO_P = DataUtil.ObjectToIntTryParse(dr["AGOSTO_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.AGOSTO_C = DataUtil.ObjectToIntTryParse(dr["AGOSTO_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.SETIEMBRE_P = DataUtil.ObjectToIntTryParse(dr["SETIEMBRE_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.SETIEMBRE_C = DataUtil.ObjectToIntTryParse(dr["SETIEMBRE_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.OCTUBRE_P = DataUtil.ObjectToIntTryParse(dr["OCTUBRE_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.OCTUBRE_C = DataUtil.ObjectToIntTryParse(dr["OCTUBRE_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.NOVIEMBRE_P = DataUtil.ObjectToIntTryParse(dr["NOVIEMBRE_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.NOVIEMBRE_C = DataUtil.ObjectToIntTryParse(dr["NOVIEMBRE_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.DICIEMBRE_P = DataUtil.ObjectToIntTryParse(dr["DICIEMBRE_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.DICIEMBRE_C = DataUtil.ObjectToIntTryParse(dr["DICIEMBRE_CUMPLIDO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.TOTAL_P = DataUtil.ObjectToIntTryParse(dr["TOTAL_REGISTRADO"]);
                        o_TGENM_PLAN_ANUAL_MEDICO.TOTAL_C = DataUtil.ObjectToIntTryParse(dr["TOTAL_CUMPLIDO"]);                        
                        l_GENM_PLAN_ANUAL_MEDICO.Add(o_TGENM_PLAN_ANUAL_MEDICO);
                    }
                    Plan_Medico.l_BE_Plan_Meses = l_GENM_PLAN_ANUAL_MEDICO;

                    List<T_MAE_MES> l_MAE_MES = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_TMAE_MES = new T_MAE_MES();
                        o_TMAE_MES.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_TMAE_MES.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_MAE_MES.Add(o_TMAE_MES);
                    }
                    Plan_Medico.l_T_Mae_Mes = l_MAE_MES;

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        Plan_Medico.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        Plan_Medico.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        Plan_Medico.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                    }
                    
                    cn.Close();

                    return Plan_Medico;
                }
            }
        }

        public T_GENM_PLAN_MEDICO prd_rpt_discrepancia_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_rpt_discrepancia_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Plan_Medico.XID_PLAN_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_MEDICO Plan_Medico = new T_GENM_PLAN_MEDICO();

                    List<T_GENM_INSPECCION_MEDICO> l_GENM_INSPECCION_MEDICO = new List<T_GENM_INSPECCION_MEDICO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION_MEDICO o_TGENM_INSPECCION_MEDICO = new T_GENM_INSPECCION_MEDICO();
                        o_TGENM_INSPECCION_MEDICO.ROWN = DataUtil.ObjectToIntTryParse(dr["ROWN"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_ANO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_TGENM_INSPECCION_MEDICO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["DESC_EMPRESA"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_TGENM_INSPECCION_MEDICO.DES_FECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        o_TGENM_INSPECCION_MEDICO.ESTADO_ISNPECCION = DataUtil.ObjectToStringTryParse(dr["ESTADO_ISNPECCION"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_TGENM_INSPECCION_MEDICO.OACI = DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        o_TGENM_INSPECCION_MEDICO.OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]);
                        o_TGENM_INSPECCION_MEDICO.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                        o_TGENM_INSPECCION_MEDICO.NUMERO_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]);
                        o_TGENM_INSPECCION_MEDICO.FECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_TIPO_ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_ACTIVIDAD"]);
                        o_TGENM_INSPECCION_MEDICO.DESC_ESTADO_DISCREPANCIA = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_DISCREPANCIA"]);
                        o_TGENM_INSPECCION_MEDICO.o_T_GENM_DOC_DISC_MEDICO = new T_GENM_DOC_DISC_MEDICO();
                        o_TGENM_INSPECCION_MEDICO.o_T_GENM_DOC_DISC_MEDICO.NRO_DOC = DataUtil.ObjectToStringTryParse(dr["NRO_DOC"]);
                        o_TGENM_INSPECCION_MEDICO.o_T_GENM_DOC_DISC_MEDICO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_DESCRIPCION"]);
                        o_TGENM_INSPECCION_MEDICO.o_T_GENM_DOC_DISC_MEDICO.DESC_DOCUMENTO_DISCREPANCIA = DataUtil.ObjectToStringTryParse(dr["DESC_DOCUMENTO_DISCREPANCIA"]);
                        o_TGENM_INSPECCION_MEDICO.o_T_GENM_DOC_DISC_MEDICO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_DOCUMENTO"]);
                        o_TGENM_INSPECCION_MEDICO.o_T_GENM_DOC_DISC_MEDICO.XFECHA_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["XFECHA_DOCUMENTO"]);
                        l_GENM_INSPECCION_MEDICO.Add(o_TGENM_INSPECCION_MEDICO);
                    }
                    Plan_Medico.l_T_Genm_Inspeccion_Medico = l_GENM_INSPECCION_MEDICO;
                    
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        Plan_Medico.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        Plan_Medico.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        Plan_Medico.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                    }

                    cn.Close();

                    return Plan_Medico;
                }
            }
        }

    }
}
