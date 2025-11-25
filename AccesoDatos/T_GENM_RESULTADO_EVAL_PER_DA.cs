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
    public class T_GENM_RESULTADO_EVAL_PER_DA : BaseConexion
    {
        public T_GENM_RESULTADO_EVAL_PER prd_get_resultado_personal(T_GENM_RESULTADO_EVAL_PER o_Resultado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PERSONAL.prd_get_resultado_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Organigrama_Per", OracleDbType.Int32, ParameterDirection.Input).Value = o_Resultado.XID_ORGANIGRAMA_PER.Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Resultado.XID_ORGANIGRAMA_PER.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Formato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Puntaje", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESULTADO_EVAL_PER o_Formato_Eval = new T_GENM_RESULTADO_EVAL_PER();

                    List<T_MAE_FORMATO_PER> l_Formato = new List<T_MAE_FORMATO_PER>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FORMATO_PER o_Formatos = new T_MAE_FORMATO_PER();
                        o_Formatos.ID_FORMATO_PER = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_PER"]);
                        o_Formatos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Formatos.NOMBRE_FACTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_FACTOR"]);
                        o_Formatos.ID_CALIFICACION_PER = DataUtil.ObjectToIntTryParse(dr["ID_CALIFICACION_PER"]);
                        o_Formatos.ID_FORMATO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_ORIGEN"]);
                        o_Formatos.ID_TIPO_FORMATO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_FORMATO"]);
                        o_Formatos.NUMERO = DataUtil.ObjectToIntTryParse(dr["NUMERO"]);
                        o_Formatos.XID_FORMATO_PER = CShrapEncryption.EncryptString(dr["ID_FORMATO_PER"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Formato.Add(o_Formatos);
                    }
                    o_Formato_Eval.l_T_MAE_FORMATO_PER = l_Formato;

                    List<T_MAE_CALIFICACION_PER> l_Calificacion = new List<T_MAE_CALIFICACION_PER>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_CALIFICACION_PER o_Calificacion = new T_MAE_CALIFICACION_PER();
                        o_Calificacion.ID_CALIFICACION_PER = DataUtil.ObjectToIntTryParse(dr["ID_CALIFICACION_PER"]);
                        o_Calificacion.ID_FORMATO_PER = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_PER"]);
                        o_Calificacion.PESO = DataUtil.ObjectToIntTryParse(dr["PESO"]);
                        o_Calificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Calificacion.XID_CALIFICACION_PER = CShrapEncryption.EncryptString(dr["ID_CALIFICACION_PER"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Calificacion.Add(o_Calificacion);
                    }
                    o_Formato_Eval.l_T_MAE_CALIFICACION_PER = l_Calificacion;

                    o_Formato_Eval.o_T_GENM_EVALUACION_PER = new T_GENM_EVALUACION_PER();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        
                        o_Formato_Eval.o_T_GENM_EVALUACION_PER.XFECHA_RESULTADO = DataUtil.ObjectToStringTryParse(dr["FECHA_RESULTADO"]);
                    }

                    List<T_MAE_GRADO_VALOR_PER> l_Puntaje = new List<T_MAE_GRADO_VALOR_PER>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_GRADO_VALOR_PER o_Puntaje = new T_MAE_GRADO_VALOR_PER();
                        o_Puntaje.ID_GRADO_VALOR_PER = DataUtil.ObjectToIntTryParse(dr["ID_GRADO_VALOR_PER"]);
                        o_Puntaje.NIVEL_VALORATIVO = DataUtil.ObjectToStringTryParse(dr["NIVEL_VALORATIVO"]);
                        o_Puntaje.PUNTAJE_MINIMO = DataUtil.ObjectToIntTryParse(dr["PUNTAJE_MINIMO"]);
                        o_Puntaje.PUNTAJE_MAXIMO = DataUtil.ObjectToIntTryParse(dr["PUNTAJE_MAXIMO"]);
                        l_Puntaje.Add(o_Puntaje);
                    }
                    o_Formato_Eval.l_T_MAE_GRADO_VALOR_PER = l_Puntaje;

                    cn.Close();

                    return o_Formato_Eval;
                }
            }
        }

    }
}
