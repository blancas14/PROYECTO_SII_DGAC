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
    public class T_GENM_PASOS_EVAL_PRACTICA_DA : BaseConexion
    {
        public T_GENM_PASOS_EVAL_PRACTICA prd_sel_pasos_evaluacion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_sel_pasos_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Eval_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Pasos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Programacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PASOS_EVAL_PRACTICA o_Pasos_Evaluacion = new T_GENM_PASOS_EVAL_PRACTICA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PASOS_EVAL_PRACTICA> l_Pasos_Evaluacion = new List<T_GENM_PASOS_EVAL_PRACTICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PASOS_EVAL_PRACTICA o_pasos_eval = new T_GENM_PASOS_EVAL_PRACTICA();
                        o_pasos_eval.PASO = Convert.ToInt32(dr["PASO"].ToString());
                        o_pasos_eval.NOMBRE_SOLICITANTE = dr["NOMBRE_SOLICITANTE"].ToString();
                        o_pasos_eval.DESC_SITUACION = dr["DESCRIPCION"].ToString();
                        o_pasos_eval.DESC_LICENCIA = dr["DESC_LICENCIA"].ToString();
                        o_pasos_eval.DESC_TRAMITE = dr["DESC_TRAMITE"].ToString();
                        o_pasos_eval.DESC_AREA = dr["DESC_AREA"].ToString();
                        o_pasos_eval.ID_SITUACION_EVAL_PRACTICA = Convert.ToInt32(dr["ID_SITUACION_EVAL_PRACTICA"].ToString());
                        o_pasos_eval.FLG_SITUACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SITUACION"].ToString()));                        
                        l_Pasos_Evaluacion.Add(o_pasos_eval);
                    }
                    o_Pasos_Evaluacion.l_T_Pasos_Evaluacion = l_Pasos_Evaluacion;

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PROGRAMACION_EVALUACION o_Programacion_Eval = new T_GENM_PROGRAMACION_EVALUACION();
                        o_Programacion_Eval.ID_PROGRAMACION_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_PROGRAMACION_EVALUACION"]);
                        o_Programacion_Eval.ID_EVAL_PRACTICA_ONLINE = DataUtil.ObjectToIntTryParse(dr["ID_EVAL_PRACTICA_ONLINE"]);
                        o_Programacion_Eval.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"].ToString());
                        o_Programacion_Eval.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"].ToString());
                        o_Programacion_Eval.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"].ToString());
                        o_Programacion_Eval.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"].ToString());
                        o_Programacion_Eval.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"].ToString());
                        o_Programacion_Eval.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"].ToString());
                        o_Programacion_Eval.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"].ToString());
                        o_Programacion_Eval.DESC_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESC_LUGAR"].ToString());
                        o_Programacion_Eval.DESC_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_DEPARTAMENTO"].ToString());
                        o_Programacion_Eval.DESC_PROVINCIA = DataUtil.ObjectToStringTryParse(dr["DESC_PROVINCIA"].ToString());
                        o_Programacion_Eval.DESC_DISTRITO = DataUtil.ObjectToStringTryParse(dr["DESC_DISTRITO"].ToString());

                        o_Pasos_Evaluacion.o_GENM_PROGRAMACION_EVALUACION = o_Programacion_Eval;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_INSPECCION_EVALUACION o_Inspeccion_Eval = new T_GENM_INSPECCION_EVALUACION();
                        o_Inspeccion_Eval.ID_INSPECCION_EVALUACION = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_EVALUACION"]);
                        o_Inspeccion_Eval.ID_EVAL_PRACTICA_ONLINE = DataUtil.ObjectToIntTryParse(dr["ID_EVAL_PRACTICA_ONLINE"]);
                        o_Inspeccion_Eval.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"].ToString());
                        o_Inspeccion_Eval.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"].ToString());
                        o_Inspeccion_Eval.LUGAR_INICIO = DataUtil.ObjectToStringTryParse(dr["LUGAR_INICIO"].ToString());
                        o_Inspeccion_Eval.LUGAR_FIN = DataUtil.ObjectToStringTryParse(dr["LUGAR_FIN"].ToString());
                        o_Inspeccion_Eval.DESC_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_DEPARTAMENTO"].ToString());
                        o_Inspeccion_Eval.DESC_PROVINCIA = DataUtil.ObjectToStringTryParse(dr["DESC_PROVINCIA"].ToString());
                        o_Inspeccion_Eval.DESC_DISTRITO = DataUtil.ObjectToStringTryParse(dr["DESC_DISTRITO"].ToString());
                        o_Inspeccion_Eval.XMATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"].ToString());

                        o_Pasos_Evaluacion.o_GENM_INSPECCION_EVALUACION = o_Inspeccion_Eval;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        o_Pasos_Evaluacion.FLG_PROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PROGRAMADO"].ToString()));
                        o_Pasos_Evaluacion.FLG_INSPECCIONADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_INSPECCIONADO"].ToString()));
                    }

                    cn.Close();
                    return o_Pasos_Evaluacion;
                }
            }
        }
    }
}
