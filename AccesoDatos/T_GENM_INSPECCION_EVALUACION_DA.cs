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
    public class T_GENM_INSPECCION_EVALUACION_DA : BaseConexion
    {
        public T_GENM_INSPECCION_EVALUACION prd_sel_inspeccion_eval(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_sel_inspeccion_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Eval_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Programacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INSPECCION_EVALUACION o_Inspeccion_Evaluacion = new T_GENM_INSPECCION_EVALUACION();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_EVALUACION o_Programa_Evaluacion = new T_GENM_PROGRAMACION_EVALUACION();
                        o_Programa_Evaluacion.XID_PROGRAMACION_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_EVALUACION"].ToString(), VariablesWeb.AuthKey);
                        o_Programa_Evaluacion.XID_EVAL_PRACTICA_ONLINE = CShrapEncryption.EncryptString(dr["ID_EVAL_PRACTICA_ONLINE"].ToString(), VariablesWeb.AuthKey);
                        o_Programa_Evaluacion.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Programa_Evaluacion.DESCRIPCION_GIRO = dr["DESCRIPCION_GIRO"].ToString();
                        o_Programa_Evaluacion.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Programa_Evaluacion.NOMBRE_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString();
                        o_Programa_Evaluacion.NOMBRE_SOLICITANTE = dr["NOMBRE_SOLICITANTE"].ToString();
                        o_Programa_Evaluacion.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Programa_Evaluacion.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);

                        o_Inspeccion_Evaluacion.o_GENM_PROGRAMACION_EVALUACION = o_Programa_Evaluacion;
                    }
                    
                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Evaluacion.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Evaluacion.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Evaluacion.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Evaluacion.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Evaluacion.T_GENM_DEPARTAMENTO = Departamentos;
                    
                    cn.Close();
                    return o_Inspeccion_Evaluacion;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_insp_eval_prac(T_GENM_INSPECCION_EVALUACION o_Inspeccion_Eval)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_inserta_insp_eval_prac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Programacion_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Inspeccion_Eval.XID_PROGRAMACION_EVALUACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Eval_Practica_Online", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Inspeccion_Eval.XID_EVAL_PRACTICA_ONLINE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Inspeccion_Eval.FECHA_INSPECCION);
                    
                    if (o_Inspeccion_Eval.ID_TIPO_LUGAR == 883)
                    {
                        cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_AERODROMO_INICIO;
                        cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_AERODROMO_FIN;
                        cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                        cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                        cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                    }
                    else if(o_Inspeccion_Eval.ID_TIPO_LUGAR == 901)
                    {
                        cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_HELIPUERTO_INICIO;
                        cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_HELIPUERTO_FIN;
                        cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                        cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                        cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = "";
                    }
                    else if (o_Inspeccion_Eval.ID_TIPO_LUGAR == 902)
                    {
                        cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = null;
                        cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = null;
                        cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Inspeccion_Eval.XDEPARTAMENTO) ? null : (CShrapEncryption.DecryptString(o_Inspeccion_Eval.XDEPARTAMENTO, VariablesWeb.AuthKey)));
                        cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Inspeccion_Eval.XPROVINCIA) ? null : (CShrapEncryption.DecryptString(o_Inspeccion_Eval.XPROVINCIA, VariablesWeb.AuthKey)));
                        cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Inspeccion_Eval.XDISTRITO) ? null : (CShrapEncryption.DecryptString(o_Inspeccion_Eval.XDISTRITO, VariablesWeb.AuthKey)));
                    }

                    cmd.Parameters.Add("In_Id_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.XMATRICULA == null ? null : o_Inspeccion_Eval.XMATRICULA;
                    cmd.Parameters.Add("In_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Inspeccion_Eval.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Inspeccion_Eval.FEC_REG;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_Eval.OBSERVACION).ToUpper();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_Eval.ID_COORDINACION_TECNICA;
                    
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
