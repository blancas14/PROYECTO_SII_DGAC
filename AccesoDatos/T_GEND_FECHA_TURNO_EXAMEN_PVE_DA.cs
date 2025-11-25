using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_FECHA_TURNO_EXAMEN_PVE_DA : BaseConexion
    {
        public List<T_GEND_FECHA_TURNO_EXAMEN_PVE> prd_Search_Fecha_Turno_Examen_Pve(T_GEND_FECHA_TURNO_EXAMEN_PVE p_Genm_Fecha_Turno_Examen_Pve, string StartDate, string EndDate)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SEARCH_FEC_TURNO_EXAM_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Fecha_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Turno_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Fecha_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Fecha_Turno_Examen_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_StartDate", OracleDbType.Varchar2, ParameterDirection.Input).Value = StartDate;
                    cmd.Parameters.Add("In_EndDate", OracleDbType.Varchar2, ParameterDirection.Input).Value = EndDate;
                    cmd.Parameters.Add("Out_Cur_Fecha_Turno_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_FECHA_TURNO_EXAMEN_PVE> l_Gend_Fecha_Turno_Examen_Pve = new List<T_GEND_FECHA_TURNO_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_FECHA_TURNO_EXAMEN_PVE o_Gend_Fecha_Turno_Examen_Pve = new T_GEND_FECHA_TURNO_EXAMEN_PVE();
                        o_Gend_Fecha_Turno_Examen_Pve.XID_FECHA_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_FECHA_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Fecha_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Fecha_Turno_Examen_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Gend_Fecha_Turno_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Gend_Fecha_Turno_Examen_Pve.CAPACIDAD = DataUtil.ObjectToInt(dr["CAPACIDAD"]);
                        o_Gend_Fecha_Turno_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Fecha_Turno_Examen_Pve.title = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Gend_Fecha_Turno_Examen_Pve.start = DateTime.ParseExact(DataUtil.ObjectToString(dr["FECHA_HORA_INICIAL"]), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                        o_Gend_Fecha_Turno_Examen_Pve.end = DateTime.ParseExact(DataUtil.ObjectToString(dr["FECHA_HORA_INICIAL"]), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                        l_Gend_Fecha_Turno_Examen_Pve.Add(o_Gend_Fecha_Turno_Examen_Pve);
                    }

                    cn.Close();

                    return l_Gend_Fecha_Turno_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Programacion_Exam_Pve(T_AUX_PROGRAMACION_EXAM_PVE o_Aux_Programacion_Exam_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_INSERT_PROGRAM_EXAM_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Aux_Programacion_Exam_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Aux_Programacion_Exam_Pve.XFECHA_EVALUACION_DESDE;
                    cmd.Parameters.Add("In_Fecha_Evaluacion_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Aux_Programacion_Exam_Pve.XFECHA_EVALUACION_HASTA;
                    cmd.Parameters.Add("In_Xml_Turno_Examen_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Aux_Programacion_Exam_Pve.XIDS_TURNO_EXAMEN_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Aux_Programacion_Exam_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Aux_Programacion_Exam_Pve.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }
    }
}
