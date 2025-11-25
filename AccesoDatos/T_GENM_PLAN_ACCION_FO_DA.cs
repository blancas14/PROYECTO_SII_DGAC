using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using AccesoDatos.Base;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PLAN_ACCION_FO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_plan_accion_ibis(T_GENM_PLAN_ACCION_FO cabecera, XElement xEleDetalle, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_insertar_plan_accion_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Plan_Accion_FO", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Codigo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Notificacion_FO", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(cabecera.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = cabecera.ID_PERSONA_JRUIDICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(cabecera.DESCRIPCION);
                    cmd.Parameters.Add("In_Rap", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(cabecera.RAP);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(cabecera.RAZON_SOCIAL);
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = cabecera.FIRMA;
                    cmd.Parameters.Add("In_Persona", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(cabecera.PERSONA);
                    cmd.Parameters.Add("In_Fecha_Plan", OracleDbType.Date, ParameterDirection.Input).Value = cabecera.FECHA_PLAN_ACCION;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(cabecera.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = cabecera.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = cabecera.FEC_REG;
                    
                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Detalle", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDetalle.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Archivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivo.ToString();

                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Plan_Accion", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Codigo", cmd.Parameters[3].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public List<T_GENM_PLAN_ACCION_FO> prd_pag_plan_accion_fo(string Index, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_pag_plan_accion_fo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PLAN_ACCION_FO> lPlanAccion = new List<T_GENM_PLAN_ACCION_FO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_ACCION_FO oPlanAccion = new T_GENM_PLAN_ACCION_FO();
                        oPlanAccion.XID_PLAN_ACCION_FO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PLAN_ACCION_FO"]), VariablesWeb.AuthKey);
                        oPlanAccion.FECHA_PLAN = DataUtil.ObjectToString(dr["FECHA_PLAN"]);
                        oPlanAccion.NUM_ANO_PLAN = DataUtil.ObjectToString(dr["NUM_ANO_PLAN"]);                        
                        oPlanAccion.ID_FILE_PLAN_ACCION_FO = DataUtil.ObjectToIntTryParse(dr["ID_FILE_PLAN_ACCION_FO"]);
                        oPlanAccion.FLG_ACTIVO = DataUtil.ObjectToString(dr["FLG_ACTIVO"]);
                        oPlanAccion.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        lPlanAccion.Add(oPlanAccion);
                    }

                    cn.Close();

                    return lPlanAccion;
                }
            }
        }

    }
}
