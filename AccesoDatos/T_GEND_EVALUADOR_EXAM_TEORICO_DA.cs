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

namespace AccesoDatos
{
    public class T_GEND_EVALUADOR_EXAM_TEORICO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Join_Evaluador_Exam_Teorico(T_GEND_EVALUADOR_EXAM_TEORICO o_Genm_Evaluador_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_JOIN_EVAL_EXAM_TEORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Username", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluador_Exam_Teorico.USERNAME;
                    cmd.Parameters.Add("In_Cod_Evaluador_Examen_Pve", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluador_Exam_Teorico.COD_EVALUADOR_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Evaluador_Exam_Teorico.FEC_REG;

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

        public Dictionary<string, object> prd_Leave_Evaluador_Exam_Teorico(T_GEND_EVALUADOR_EXAM_TEORICO o_Genm_Evaluador_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_LEAVE_EVAL_EXAM_TEORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Cod_Evaluador_Examen_Pve", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Evaluador_Exam_Teorico.COD_EVALUADOR_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Evaluador_Exam_Teorico.FEC_ACT;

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

        public List<T_GEND_EVALUADOR_EXAM_TEORICO> prd_Select_Evaluador_Exam_Teorico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_SELECT_EVAL_EXAM_TEORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Evaluador_Exam_Teorico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EVALUADOR_EXAM_TEORICO> l_Genm_Evaluador_Exam_Teorico = new List<T_GEND_EVALUADOR_EXAM_TEORICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EVALUADOR_EXAM_TEORICO o_Genm_Evaluador_Exam_Teorico = new T_GEND_EVALUADOR_EXAM_TEORICO();
                        o_Genm_Evaluador_Exam_Teorico.USERNAME = DataUtil.ObjectToString(dr["USERNAME"]);
                        o_Genm_Evaluador_Exam_Teorico.COD_EVALUADOR_EXAMEN_PVE = DataUtil.ObjectToString(dr["COD_EVALUADOR_EXAMEN_PVE"]);
                        o_Genm_Evaluador_Exam_Teorico.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluador_Exam_Teorico.FLG_CONECTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_CONECTADO"]));
                        o_Genm_Evaluador_Exam_Teorico.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Evaluador_Exam_Teorico.Add(o_Genm_Evaluador_Exam_Teorico);
                    }

                    cn.Close();

                    return l_Genm_Evaluador_Exam_Teorico;
                }
            }
        }
    }
}
