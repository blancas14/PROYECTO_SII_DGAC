using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PARTE_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar el parte de la aeronave*/
        public Dictionary<string, object> prd_inserta_parte_aero_pa(T_GENM_PARTE_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_parte_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    string mes = o_TGEND_AERONAVEPABANDEJA.XDESMES;
                    string anio = o_TGEND_AERONAVEPABANDEJA.XDESANO;
                    string fecha = "01/"+mes.PadLeft(2, '0') + "/" + anio;
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XCONTREGISTRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_FechaInformacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(fecha.Trim()).Date;
                    cmd.Parameters.Add("In_IdTipoSituacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XTIPO_SITUACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_HoraFechaTurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGEND_AERONAVEPABANDEJA.HORA_FECHA_TURM).Date;
                    cmd.Parameters.Add("In_HoraTotalAnteriorHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_TOTAL_ANTERIOR_HORA;
                    cmd.Parameters.Add("In_HoraTotalAnteriorMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_TOTAL_ANTERIOR_MINUTO;
                    cmd.Parameters.Add("In_HoraMesHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_MES_HORA;
                    cmd.Parameters.Add("In_HoraMesMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_MES_MINUTO;
                    cmd.Parameters.Add("In_HoraAcumuladoHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ACUMULADO_HORA;
                    cmd.Parameters.Add("In_HoraAcumuladoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ACUMULADO_MINUTO;
                    cmd.Parameters.Add("In_HoraLimiteOhHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_LIMITE_OH_HORA;
                    cmd.Parameters.Add("In_HoraLimiteOhMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_LIMITE_OH_MINUTO;
                    cmd.Parameters.Add("In_HoraUltimoOhHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ULTIMO_OH_HORA;
                    cmd.Parameters.Add("In_HoraUltimoOhMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ULTIMO_OH_MINUTO;
                    cmd.Parameters.Add("In_HoraOperacionHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_OPERACION_HORA;
                    cmd.Parameters.Add("In_HoraOperacionMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_OPERACION_MINUTO;
                    cmd.Parameters.Add("In_HoraObservacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_OBSERVACION;
                    cmd.Parameters.Add("In_CicloFechaTurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGEND_AERONAVEPABANDEJA.CICLO_FECHA_TURM).Date;
                    cmd.Parameters.Add("In_CicloTotalAnterior", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_TOTAL_ANTERIOR;
                    cmd.Parameters.Add("In_CicloHoraMes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_HORA_MES;
                    cmd.Parameters.Add("In_CicloTotalAcumulado", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_TOTAL_ACUMULADO;
                    cmd.Parameters.Add("In_CicloLimiteOh", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_LIMITE_OH;
                    cmd.Parameters.Add("In_CicloUltimoOh", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_ULTIMO_OH;
                    cmd.Parameters.Add("In_CicloOperacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_OPERACION;
                    cmd.Parameters.Add("In_CicloObservacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_OBSERVACION; 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERONAVEPABANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Bandeja", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_New_Bandeja", OracleDbType.Int32).Direction = ParameterDirection.Output;
                   
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[31].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[32].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[33].Value.ToString().Trim());
                    result.Add("Id_Bandeja", cmd.Parameters[34].Value.ToString().Trim());
                    result.Add("New_Bandeja", cmd.Parameters[35].Value.ToString().Trim());

                    return result;

                }
            }
        }
        /*Permite paginar el parte de la aeronave*/
        public List<T_GENM_PARTE_AERONAVE_PA> prd_sel_pag_parte_aeronave(string XCONTREGISTRO, string XTIPO_SITU, string txtMesParteAeronave, string txtAnioParteAeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_parte_aeronave", cn))
                {

                    string SITUACION = XTIPO_SITU.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(XTIPO_SITU.ToString().Trim(), VariablesWeb.AuthKey);
                    string MES = txtMesParteAeronave.Equals(string.Empty) == true ? "0" : txtMesParteAeronave.ToString().Trim();
                    string ANIO = txtAnioParteAeronave.Equals(string.Empty) == true ? "0" : txtAnioParteAeronave.ToString().Trim();
                    
                    
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCONTREGISTRO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdSituacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(SITUACION);
                    cmd.Parameters.Add("In_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = MES.Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = ANIO.Trim();                    
                    cmd.Parameters.Add("Out_Cur_Parte_Aeronave", OracleDbType.RefCursor, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PARTE_AERONAVE_PA> l_T_Genm_Parte_Aeronave_PA = new List<T_GENM_PARTE_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PARTE_AERONAVE_PA o_T_Genm_Parte_Aeronave_PA = new T_GENM_PARTE_AERONAVE_PA();

                        o_T_Genm_Parte_Aeronave_PA.XPARTE_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_PARTE_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Parte_Aeronave_PA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Parte_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Parte_Aeronave_PA.XHORA_FECHA_TURM = dr["XHORA_FECHA_TURM"].ToString();
                        o_T_Genm_Parte_Aeronave_PA.XFECHA_INFORMACION = dr["XFECHA_INFORMACION"].ToString();
                        o_T_Genm_Parte_Aeronave_PA.XCICLO_FECHA_TURM = dr["XCICLO_FECHA_TURM"].ToString();
                        o_T_Genm_Parte_Aeronave_PA.SITUACION_AERONAVE = dr["DESCRIPCION_SITUACION"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HTOTAL_GENERAL_ANT = dr["HTOTAL_GENERAL_ANT"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HTOTAL_MES = dr["HTOTAL_MES"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HTOTAL_ACUMULADO = dr["HTOTAL_ACUMULADO"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HLIMITE_OVERHAUL = dr["HLIMITE_OVERHAUL"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HULTIMO_LIMITE_OVERHAUL = dr["HULTIMO_LIMITE_OVERHAUL"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HDISP_OPERACION = dr["HDISP_OPERACION"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.HORA_OBSERVACION = dr["HORA_OBSERVACION"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.CICLO_TOTAL_ANTERIOR = Convert.ToInt32(dr["CICLO_TOTAL_ANTERIOR"].ToString().Trim());
                        o_T_Genm_Parte_Aeronave_PA.CICLO_HORA_MES = Convert.ToInt32(dr["CICLO_HORA_MES"].ToString().Trim());
                        o_T_Genm_Parte_Aeronave_PA.CICLO_TOTAL_ACUMULADO = Convert.ToInt32(dr["CICLO_TOTAL_ACUMULADO"].ToString().Trim());
                        o_T_Genm_Parte_Aeronave_PA.CICLO_LIMITE_OH = Convert.ToInt32(dr["CICLO_LIMITE_OH"].ToString().Trim());
                        o_T_Genm_Parte_Aeronave_PA.CICLO_ULTIMO_OH = Convert.ToInt32(dr["CICLO_ULTIMO_OH"].ToString().Trim());
                        o_T_Genm_Parte_Aeronave_PA.CICLO_OPERACION = Convert.ToInt32(dr["CICLO_OPERACION"].ToString().Trim());
                        o_T_Genm_Parte_Aeronave_PA.CICLO_OBSERVACION = dr["CICLO_OBSERVACION"].ToString().Trim();
                        o_T_Genm_Parte_Aeronave_PA.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();

                        o_T_Genm_Parte_Aeronave_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        l_T_Genm_Parte_Aeronave_PA.Add(o_T_Genm_Parte_Aeronave_PA);
                    }

                    cn.Close();
                    return l_T_Genm_Parte_Aeronave_PA;
                }
            }
        }
        /*Permite listar el parte de la aeronave por el identificador del parte de la aeronave*/
        public T_GENM_PARTE_AERONAVE_PA prd_detalle_parte_aeronave_pa(T_GENM_PARTE_AERONAVE_PA o_TGENM_PARTEAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_parte_aeronave_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Parte_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_PARTEAERONAVEPA.XPARTE_AERONAVE_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Det_Part_Aer_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PARTE_AERONAVE_PA obj_TGENM_PARTEAERONAVEPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_PARTEAERONAVEPA = new T_GENM_PARTE_AERONAVE_PA();
                        obj_TGENM_PARTEAERONAVEPA.XPARTE_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_PARTE_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_PARTEAERONAVEPA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_PARTEAERONAVEPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_PARTEAERONAVEPA.XTIPO_SITUACION = CShrapEncryption.EncryptString(dr["ID_TIPO_SITUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_PARTEAERONAVEPA.HORA_TOTAL_ANTERIOR_HORA = Convert.ToInt32(dr["HORA_TOTAL_ANTERIOR_HORA"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_TOTAL_ANTERIOR_MINUTO = Convert.ToInt32(dr["HORA_TOTAL_ANTERIOR_MINUTO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_MES_HORA = Convert.ToInt32(dr["HORA_MES_HORA"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_MES_MINUTO = Convert.ToInt32(dr["HORA_MES_MINUTO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_ACUMULADO_HORA = Convert.ToInt32(dr["HORA_ACUMULADO_HORA"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_ACUMULADO_MINUTO = Convert.ToInt32(dr["HORA_ACUMULADO_MINUTO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_LIMITE_OH_HORA = Convert.ToInt32(dr["HORA_LIMITE_OH_HORA"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_LIMITE_OH_MINUTO = Convert.ToInt32(dr["HORA_LIMITE_OH_MINUTO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_ULTIMO_OH_HORA = Convert.ToInt32(dr["HORA_ULTIMO_OH_HORA"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_ULTIMO_OH_MINUTO = Convert.ToInt32(dr["HORA_ULTIMO_OH_MINUTO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_OPERACION_HORA = Convert.ToInt32(dr["HORA_OPERACION_HORA"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_OPERACION_MINUTO = Convert.ToInt32(dr["HORA_OPERACION_MINUTO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_OBSERVACION = dr["HORA_OBSERVACION"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.CICLO_TOTAL_ANTERIOR = Convert.ToInt32(dr["CICLO_TOTAL_ANTERIOR"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.CICLO_HORA_MES = Convert.ToInt32(dr["CICLO_HORA_MES"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.CICLO_TOTAL_ACUMULADO = Convert.ToInt32(dr["CICLO_TOTAL_ACUMULADO"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.CICLO_LIMITE_OH = Convert.ToInt32(dr["CICLO_LIMITE_OH"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.CICLO_ULTIMO_OH = Convert.ToInt32(dr["CICLO_ULTIMO_OH"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.CICLO_OPERACION = Convert.ToInt32(dr["CICLO_OPERACION"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.CICLO_OBSERVACION = dr["CICLO_OBSERVACION"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.FECHA_INFORMACION = Convert.ToDateTime(dr["FECHA_INFORMACION"].ToString());
                        obj_TGENM_PARTEAERONAVEPA.HORA_FECHA_TURM = dr["HORA_FECHA_TURM"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.CICLO_FECHA_TURM = dr["CICLO_FECHA_TURM"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.MATRICULA = dr["MATRICULA"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.MODELO = dr["MODELO"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.ID_PARTE_AERONAVE_PA = 0;
                        obj_TGENM_PARTEAERONAVEPA.XDESMES = dr["MES_INFO"].ToString();
                        obj_TGENM_PARTEAERONAVEPA.XDESANO = dr["ANO_INFO"].ToString();

                    }

                    cn.Close();
                    return obj_TGENM_PARTEAERONAVEPA;

                }
            }
        }

        /*Permite listar los años del parte mensual*/
        public List<T_GENM_PARTE_AERONAVE_PA> prd_select_ano()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PARTE_AERONAVE_PA> l_T_Genm_Parte_Aeronave_PA = new List<T_GENM_PARTE_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PARTE_AERONAVE_PA o_TGENM_PARTEAERONAVEPA = new T_GENM_PARTE_AERONAVE_PA();
                        o_TGENM_PARTEAERONAVEPA.XANO = dr["ID_ANO"].ToString().Trim();
                        o_TGENM_PARTEAERONAVEPA.XDESANO = dr["ANO"].ToString().Trim();
                        l_T_Genm_Parte_Aeronave_PA.Add(o_TGENM_PARTEAERONAVEPA);
                    }

                    cn.Close();
                    return l_T_Genm_Parte_Aeronave_PA;
                }
            }
        }

        /*Permite listar los meses del parte mensual*/
        public List<T_GENM_PARTE_AERONAVE_PA> prd_select_mes()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_mes", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PARTE_AERONAVE_PA> l_T_Genm_Parte_Aeronave_PA = new List<T_GENM_PARTE_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PARTE_AERONAVE_PA o_TGENM_PARTEAERONAVEPA = new T_GENM_PARTE_AERONAVE_PA();
                        o_TGENM_PARTEAERONAVEPA.XMES = Convert.ToInt32(dr["ID_MES"].ToString());
                        o_TGENM_PARTEAERONAVEPA.XDESMES = dr["DESCRIPCION"].ToString().Trim();
                        l_T_Genm_Parte_Aeronave_PA.Add(o_TGENM_PARTEAERONAVEPA);
                    }

                    cn.Close();
                    return l_T_Genm_Parte_Aeronave_PA;
                }
            }
        }
        //actualiza parte de aeronave
        public Dictionary<string, object> prd_actualiza_parte_aero_pa(T_GENM_PARTE_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_parte_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    string mes = o_TGEND_AERONAVEPABANDEJA.XDESMES;
                    string anio = o_TGEND_AERONAVEPABANDEJA.XDESANO;
                    string fecha = "01/" + mes.PadLeft(2, '0') + "/" + anio;

                    cmd.Parameters.Add("In_Id_Parte_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XPARTE_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XCONTREGISTRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_FechaInformacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(fecha.Trim()).Date;
                    cmd.Parameters.Add("In_IdTipoSituacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XTIPO_SITUACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_HoraFechaTurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGEND_AERONAVEPABANDEJA.HORA_FECHA_TURM).Date;
                    cmd.Parameters.Add("In_HoraTotalAnteriorHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_TOTAL_ANTERIOR_HORA;
                    cmd.Parameters.Add("In_HoraTotalAnteriorMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_TOTAL_ANTERIOR_MINUTO;
                    cmd.Parameters.Add("In_HoraMesHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_MES_HORA;
                    cmd.Parameters.Add("In_HoraMesMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_MES_MINUTO;
                    cmd.Parameters.Add("In_HoraAcumuladoHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ACUMULADO_HORA;
                    cmd.Parameters.Add("In_HoraAcumuladoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ACUMULADO_MINUTO;
                    cmd.Parameters.Add("In_HoraLimiteOhHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_LIMITE_OH_HORA;
                    cmd.Parameters.Add("In_HoraLimiteOhMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_LIMITE_OH_MINUTO;
                    cmd.Parameters.Add("In_HoraUltimoOhHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ULTIMO_OH_HORA;
                    cmd.Parameters.Add("In_HoraUltimoOhMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_ULTIMO_OH_MINUTO;
                    cmd.Parameters.Add("In_HoraOperacionHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_OPERACION_HORA;
                    cmd.Parameters.Add("In_HoraOperacionMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_OPERACION_MINUTO;
                    cmd.Parameters.Add("In_HoraObservacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.HORA_OBSERVACION;
                    cmd.Parameters.Add("In_CicloFechaTurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGEND_AERONAVEPABANDEJA.CICLO_FECHA_TURM).Date;
                    cmd.Parameters.Add("In_CicloTotalAnterior", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_TOTAL_ANTERIOR;
                    cmd.Parameters.Add("In_CicloHoraMes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_HORA_MES;
                    cmd.Parameters.Add("In_CicloTotalAcumulado", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_TOTAL_ACUMULADO;
                    cmd.Parameters.Add("In_CicloLimiteOh", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_LIMITE_OH;
                    cmd.Parameters.Add("In_CicloUltimoOh", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_ULTIMO_OH;
                    cmd.Parameters.Add("In_CicloOperacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_OPERACION;
                    cmd.Parameters.Add("In_CicloObservacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.CICLO_OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERONAVEPABANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[32].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[33].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> Prd_Delete_ParteMensual(T_GENM_PARTE_AERONAVE_PA o_T_GENM_PARTE_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_delete_ParteAeronavePA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ParteAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_PARTE_AERONAVE_PA.XPARTE_AERONAVE_PA,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PARTE_AERONAVE_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_PARTE_AERONAVE_PA.FEC_ACT;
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


    }
}
