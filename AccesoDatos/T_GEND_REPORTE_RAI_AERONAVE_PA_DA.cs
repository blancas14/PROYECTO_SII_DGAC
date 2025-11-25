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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_REPORTE_RAI_AERONAVE_PA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Inserta_Notificacion_Rai(T_GEND_REPORTE_RAI_AERONAVE_PA objReporteRai, XElement xEleInspectorRai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_Inserta_Notif_Rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Flg_OpcionMatricula", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objReporteRai.FLG_OPCION_MATRICULA).ToString();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteRai.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_AeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(objReporteRai.MATRICULA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objReporteRai.XID_PERSONA_JURIDICA).Equals(string.Empty) ? 0 :  DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objReporteRai.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Area_Restrictiva", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteRai.XID_AREA_RESTRICTIVA_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Fase_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteRai.XID_FASE_VUELO_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_PrecategorizacionRai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteRai.XID_PRECATEGORIZACION_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_TipoOcurrencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteRai.XID_TIPO_OCURRENCIA_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objReporteRai.OBSERVACION.ToString().Trim();
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objReporteRai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objReporteRai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(objReporteRai.FEC_REG);
                    cmd.Parameters.Add("In_EleInspRai", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInspectorRai.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_Inserta_NotiAlerta_RAI(T_GEND_REPORTE_RAI_AERONAVE_PA objReporteRai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_Inserta_NotiAlerta_RAI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objReporteRai.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_REPORTE_RAI_AERONAVE_PA> prd_sel_pag_Notificacion_Rai(string objDesde, string objHasta, Boolean obj_Valor, int page = 1, int pageSize = 20)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_sel_pag_Notificacion_Rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_FechaDesde", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDesde.Trim();
                    cmd.Parameters.Add("In_FechaHasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = objHasta.Trim();
                    cmd.Parameters.Add("In_flg_opcion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_Valor);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("Out_Cur_NotificacionRai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_REPORTE_RAI_AERONAVE_PA> l_GEND_REPORTE_RAI_AERONAVE_PA = new List<T_GEND_REPORTE_RAI_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_REPORTE_RAI_AERONAVE_PA o_GEND_REPORTE_RAI_AERONAVE_PA = new T_GEND_REPORTE_RAI_AERONAVE_PA();
                        o_GEND_REPORTE_RAI_AERONAVE_PA.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_REPORTE_RAI_AERONAVE_PA.XID_NOTIFICACION = CShrapEncryption.EncryptString(dr["ID_NOTIFICACION_SII_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_REPORTE_RAI_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GEND_REPORTE_RAI_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GEND_REPORTE_RAI_AERONAVE_PA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GEND_REPORTE_RAI_AERONAVE_PA.STR_FECHA_NOTIFICACION = dr["STR_FEC_NOTIFICACION"].ToString().Trim();
                        o_GEND_REPORTE_RAI_AERONAVE_PA.FLG_RECEPCIONADO = dr["FLG_RECEPCION"].ToString().Trim();
                        o_GEND_REPORTE_RAI_AERONAVE_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        l_GEND_REPORTE_RAI_AERONAVE_PA.Add(o_GEND_REPORTE_RAI_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_GEND_REPORTE_RAI_AERONAVE_PA;
                }
            }


        }

    }

}
