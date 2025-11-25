using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_EXAMEN_CALIBRACION_PVE_DA: BaseConexion
    {
        public T_GENM_EXAMEN_CALIBRACION_PVE prd_Get_Examen_Calibracion_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREG_COMLIN_PVE.PRD_GET_EXAM_CALIBRACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Examen_Calibracion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_EXAMEN_CALIBRACION_PVE o_Genm_Examen_Calibracion_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Examen_Calibracion_Pve = new T_GENM_EXAMEN_CALIBRACION_PVE();
                        o_Genm_Examen_Calibracion_Pve.XID_EXAMEN_CALIBRACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_CALIBRACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Calibracion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Examen_Calibracion_Pve.CONTENIDO = DataUtil.ObjectToString(dr["CONTENIDO"]);
                        o_Genm_Examen_Calibracion_Pve.NRO_TOTAL_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_TOTAL_PREGUNTA"]);
                        o_Genm_Examen_Calibracion_Pve.NRO_MAX_INTENTO = DataUtil.ObjectToInt(dr["NRO_MAX_INTENTO"]);
                        o_Genm_Examen_Calibracion_Pve.NOTA_APROBATORIA = DataUtil.ObjectToInt(dr["NOTA_APROBATORIA"]);
                        o_Genm_Examen_Calibracion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Examen_Calibracion_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Examen_Calibracion_Pve(T_GENM_EXAMEN_CALIBRACION_PVE o_Genm_Examen_Calibracion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREG_COMLIN_PVE.PRD_UPD_EXAM_CALIBRACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Contenido", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.CONTENIDO;
                    cmd.Parameters.Add("In_Nro_Total_Pregunta", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.NRO_TOTAL_PREGUNTA;
                    cmd.Parameters.Add("In_Nro_Max_Intento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.NRO_MAX_INTENTO;
                    cmd.Parameters.Add("In_Nota_Aprobatoria", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.NOTA_APROBATORIA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Examen_Calibracion_Pve.FEC_ACT;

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
