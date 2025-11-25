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
using Entidades.Base;

namespace AccesoDatos
{
    public class T_GEND_MONITOREO_EXAM_COMLING_DA : BaseConexion
    {
        public List<T_GENM_EVALUACION_COMLING_PVE> prd_Search_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_COMLING_PVE.PRD_SEARCH_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_COMLING_PVE> l_Genm_Evaluacion_Comling_Pve = new List<T_GENM_EVALUACION_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();
                        o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluacion_Comling_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.ID_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_LENGUAJE_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.COD_EVALUACION_COMLING = DataUtil.ObjectToString(dr["COD_EVALUACION_COMLING"]);
                        o_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Evaluacion_Comling_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Evaluacion_Comling_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Genm_Evaluacion_Comling_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_EXAMEN_COMLING_PVE = DataUtil.ObjectToString(dr["DESC_EXAMEN_COMLING_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_ESTADO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.DESC_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_LENGUAJE_EXAMEN_PVE"]);
                        o_Genm_Evaluacion_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Evaluacion_Comling_Pve.Add(o_Genm_Evaluacion_Comling_Pve);
                    }

                    cn.Close();

                    return l_Genm_Evaluacion_Comling_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Cancel_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Exam_Comling)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_COMLING_PVE.PRD_CANCEL_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Comling.XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Gend_Monitoreo_Exam_Comling.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Comling.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Comling.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("connectionId", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Enable_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Exam_Comling)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_COMLING_PVE.PRD_ENABLE_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Comling.XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Comling.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Comling.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("connectionId", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Finish_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Exam_Comling)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_COMLING_PVE.PRD_FINISH_EVAL_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Comling.XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Comling.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Comling.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("connectionId", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }

        //public T_GENM_EVALUACION_COMLING_PVE prd_Buscar_Evaluacion_Comling_Pve(T_GENM_RESERVA_EXAMEN_PVE p_Genm_Evaluacion_Comling_Pve)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_COMLING_PVE.PRD_BUSCAR_EVAL_COMLING_PVE", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            //cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("In_Id_Reserva_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Evaluacion_Comling_Pve.XID_RESERVA_EXAMEN_PVE, VariablesWeb.AuthKey);
        //            cmd.Parameters.Add("Out_Cur_Evaluacion_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);

        //            T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE();

        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
        //                o_Genm_Evaluacion_Comling_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
        //                o_Genm_Evaluacion_Comling_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
        //                o_Genm_Evaluacion_Comling_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
        //                o_Genm_Evaluacion_Comling_Pve.ID_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_LENGUAJE_EXAMEN_PVE"]);
        //                o_Genm_Evaluacion_Comling_Pve.COD_EVALUACION_COMLING = DataUtil.ObjectToString(dr["COD_EVALUACION_COMLING"]);
        //                o_Genm_Evaluacion_Comling_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
        //                o_Genm_Evaluacion_Comling_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
        //                o_Genm_Evaluacion_Comling_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
        //                o_Genm_Evaluacion_Comling_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
        //                o_Genm_Evaluacion_Comling_Pve.DESC_EXAMEN_COMLING_PVE = DataUtil.ObjectToString(dr["DESC_EXAMEN_COMLING_PVE"]);
        //                o_Genm_Evaluacion_Comling_Pve.DESC_ESTADO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
        //                o_Genm_Evaluacion_Comling_Pve.DESC_LENGUAJE_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_LENGUAJE_EXAMEN_PVE"]);
        //                o_Genm_Evaluacion_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        
        //            }

        //            cn.Close();

        //            return o_Genm_Evaluacion_Comling_Pve;
        //        }
        //    }
        //}
    }
}
