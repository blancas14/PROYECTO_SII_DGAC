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

namespace AccesoDatos
{
    public class T_GENM_CENTRO_MEDICO_AUTORIZADO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public bool prd_validando_tablas(string NOMBRE_TABLA, string NOMBRE_CAMPO, string VALOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_validando_tablas", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Tabla", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_TABLA.ToString().Trim();
                    cmd.Parameters.Add("In_Columna_Tabla", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_CAMPO.ToString().Trim();
                    cmd.Parameters.Add("In_Valor", OracleDbType.Varchar2, ParameterDirection.Input).Value = VALOR.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Tabla", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        public int prd_valida_fech_medico(string XIDMEDICOEVAL, string FECHAMEDEVAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_valida_fech_medico", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XIDMEDICOEVAL.ToString().Trim());
                    cmd.Parameters.Add("In_Fecha", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(FECHAMEDEVAL);
                    cmd.Parameters.Add("Out_Cur_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    int Valida_Fecha = 0;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Valida_Fecha = Convert.ToInt32(dr["RESULTADO"].ToString().Trim());

                    }

                    cn.Close();
                    return Valida_Fecha;

                }
            }
        }

        public Dictionary<string, object> prd_insert_tmp_eval_med(T_GENM_CENTRO_MEDICO_AUTORIZADO o_T_GENM_CENTRO_MEDICO_AUTORIZADO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_insert_tmp_eval_med", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Pacaleatorio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PACALEATORIO;
                    cmd.Parameters.Add("In_Pac_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_APELLIDO_PATERNO.ToUpper();
                    cmd.Parameters.Add("In_PacAlledio_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_APELLIDO_MATERNO.ToUpper();
                    cmd.Parameters.Add("In_Pac_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_NOMBRES.ToUpper();
                    cmd.Parameters.Add("In_Pac_Fec_Nac", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_FEC_NAC;
                    cmd.Parameters.Add("In_Pac_Lugar_Nac", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_LUGAR_NAC.ToUpper();
                    cmd.Parameters.Add("In_Pac_Nacionalidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_NACIONALIDAD.ToUpper();
                    cmd.Parameters.Add("In_Pac_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_DIRECCION.ToUpper();
                    cmd.Parameters.Add("In_Pac_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_TELEFONO;
                    cmd.Parameters.Add("In_Pac_Celular", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_CELULAR;
                    cmd.Parameters.Add("In_Pac_Grupo_Sanguineo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_GRUPO_SANGUINEO.ToUpper();
                    cmd.Parameters.Add("In_Id_Color_Cabello", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_COLOR_CABELLO;
                    cmd.Parameters.Add("In_Id_Color_Ojos", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_COLOR_OJOS;
                    cmd.Parameters.Add("In_Id_Tipo_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_FISICO;
                    cmd.Parameters.Add("In_Pac_Sexo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_SEXO.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Pac_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("In_Cod_Examen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.COD_EXAMEN.ToUpper();
                    cmd.Parameters.Add("In_Flg_Evaluacion", OracleDbType.Char, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FLG_EVALUACION;
                    cmd.Parameters.Add("In_Id_Tipo_Motivo_Eva_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_MOTIVO_EVA_LIC;
                    cmd.Parameters.Add("In_Id_Tipo_Clase", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_CLASE;
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_LICENCIA;
                    cmd.Parameters.Add("In_Id_Tipo_Resultado_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_RESULTADO_EXAMEN;
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_RESTRICCION_MEDICA;
                    cmd.Parameters.Add("In_Num_Historia_Clinica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.NUM_HISTORIA_CLINICA.ToUpper();
                    cmd.Parameters.Add("In_Fec_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FEC_EVALUACION;
                    cmd.Parameters.Add("In_Obs_Examen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_EXAMEN.ToUpper();
                    cmd.Parameters.Add("In_Obs_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_EVALUACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Resultado_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_RESULTADO_EVALUACION;
                    cmd.Parameters.Add("In_Obs_Alergia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_ALERGIA.ToUpper();
                    cmd.Parameters.Add("In_Obs_Sanidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.OBS_SANIDAD.ToUpper();
                    cmd.Parameters.Add("In_Pac_Talla", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_TALLA;
                    cmd.Parameters.Add("In_Pac_Peso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.PAC_PESO;
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_MEDICO_EVALUADOR;
                    cmd.Parameters.Add("In_Id_Tipo_Control_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_TIPO_CONTROL_MEDICO;
                    cmd.Parameters.Add("In_Fec_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FEC_VENCIMIENTO;
                    cmd.Parameters.Add("In_Nom_Archivotxt", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.NOM_ARCHIVOTXT.ToUpper();
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CENTRO_MEDICO_AUTORIZADO.ID_USUARIO_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[41].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[42].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public bool prd_valida_eval_existe(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string PAC_ALEACTORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_valida_eval_existe", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Int32, ParameterDirection.Input).Value = EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("In_Flg_Evaluacion", OracleDbType.Char, ParameterDirection.Input).Value = FLG_EVALUACION.ToString().Trim();
                    cmd.Parameters.Add("In_Pacaleatorio", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAC_ALEACTORIO.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Eval_Existe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        public bool prd_valida_eval_existe_one(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string PAC_ALEACTORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_valida_eval_existe_one", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Int32, ParameterDirection.Input).Value = EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("In_Flg_Evaluacion", OracleDbType.Char, ParameterDirection.Input).Value = FLG_EVALUACION.ToString().Trim();
                    cmd.Parameters.Add("In_Pacaleatorio", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAC_ALEACTORIO.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Eval_Existe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        public bool prd_valida_examen_existe(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string COD_EXAM, string PAC_ALEACTORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_valida_examen_existe", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Int32, ParameterDirection.Input).Value = EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("In_Flg_Evaluacion", OracleDbType.Char, ParameterDirection.Input).Value = FLG_EVALUACION.ToString().Trim();
                    cmd.Parameters.Add("In_Cod_Exam", OracleDbType.Varchar2, ParameterDirection.Input).Value = COD_EXAM.ToString().Trim();
                    cmd.Parameters.Add("In_Pacaleatorio", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAC_ALEACTORIO.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Exam_Existe", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);



                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();

                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["CONTADOR"].ToString()) > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        public string prd_aleatorio_eval_medica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_aleatorio_eval_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Aleatorio", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string aleatorio = cmd.Parameters[0].Value.ToString().Trim();
                    /*
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        aleatorio = dr["ALEATORIO"].ToString().Trim();

                    }
                    */
                    cn.Close();
                    return aleatorio;

                }
            }
        }

        public int prd_asoc_licencia_existe(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_asoc_licencia_existe", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Int32, ParameterDirection.Input).Value = EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("Out_Cur_Asocia_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    int Valida_Licencia = 0;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Valida_Licencia = Convert.ToInt32(dr["RESULTADO"].ToString().Trim());

                    }

                    cn.Close();
                    return Valida_Licencia;

                }
            }
        }

    }
}
