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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;
using System.Collections;

namespace AccesoDatos
{
    public class T_GENM_PLAN_ACCION_RAI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_plan_accion_rai(T_GENM_PLAN_ACCION_RAI cabecera, XElement xEleDetalle, XElement xEleArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_insertar_plan_accion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Plan_Accion_Rai", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Codigo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(cabecera.XID_NOTIFICACION_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = cabecera.ID_PERSONA_JRUIDICA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(cabecera.DESCRIPCION);
                    cmd.Parameters.Add("In_Norma_Afectada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(cabecera.NORMA_AFECTADA);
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

        public List<T_GENM_PLAN_ACCION_RAI> prd_pag_plan_accion_rai(string Index, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_pag_plan_accion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PLAN_ACCION_RAI> lPlanAccion = new List<T_GENM_PLAN_ACCION_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_ACCION_RAI oPlanAccion = new T_GENM_PLAN_ACCION_RAI();
                        oPlanAccion.XID_PLAN_ACCION_RAI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PLAN_ACCION_RAI"]), VariablesWeb.AuthKey);
                        oPlanAccion.FECHA_PLAN = DataUtil.ObjectToString(dr["FECHA_PLAN"]);
                        oPlanAccion.NUM_ANO_PLAN = DataUtil.ObjectToString(dr["NUM_ANO_PLAN"]);
                        oPlanAccion.ID_FILE_PLAN_ACCION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_FILE_PLAN_ACCION_RAI"]);
                        oPlanAccion.FLG_ACTIVO = DataUtil.ObjectToString(dr["FLG_ACTIVO"]);
                        oPlanAccion.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        lPlanAccion.Add(oPlanAccion);
                    }

                    cn.Close();

                    return lPlanAccion;
                }
            }
        }

        public Dictionary<string, object> prd_generar_plan_accion_rai(T_GEND_ENVIOS_RAI o_Plan_Accion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_generar_plan_accion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Plan_Accion_Rai", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Codigo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Plan_Accion.XID_NOTIFICACION_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Plan_Accion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Plan_Accion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Plan_Accion.FEC_REG;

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

        public T_GENM_PLAN_ACCION_RAI prd_get_plan_accion_rai(string In_Id_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_plan_accion_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notificacion_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Id_Notificacion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PLAN_ACCION_RAI o_PlanAccion = new T_GENM_PLAN_ACCION_RAI();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_PlanAccion.FECHA_PLAN = DataUtil.ObjectToStringTryParse(dr["FECHA_PLAN_ACCION"]);
                        o_PlanAccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_PlanAccion.NORMA_AFECTADA = DataUtil.ObjectToStringTryParse(dr["NORMA_AFECTADA"]);
                        //o_PlanAccion.FIRMA = (byte[])dr["FIRMA"];
                        //string base64Data = Convert.ToBase64String(o_PlanAccion.FIRMA);
                        //o_PlanAccion.CADENA_FIRMA = $"data:image/png;base64,{base64Data}";


                        if (dr["FIRMA"] != DBNull.Value && dr["FIRMA"] is byte[] firmaBytes)
                        {
                            o_PlanAccion.CADENA_FIRMA = $"data:image/png;base64,{Convert.ToBase64String(firmaBytes)}";
                        }
                        else
                        {
                            o_PlanAccion.CADENA_FIRMA = null;
                        }

                        o_PlanAccion.PERSONA = DataUtil.ObjectToStringTryParse(dr["PERSONA"]);
                        o_PlanAccion.REVISION = DataUtil.ObjectToIntTryParse(dr["REVISION"]);
                    }

                    List<T_GEND_PLAN_ACCION_RAI> l_PlanAccion = new List<T_GEND_PLAN_ACCION_RAI>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_PLAN_ACCION_RAI o_Data = new T_GEND_PLAN_ACCION_RAI();
                        o_Data.XID_DET_PLAN_ACCION_RAI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DET_PLAN_ACCION_RAI"]), VariablesWeb.AuthKey);
                        o_Data.ID_DET_PLAN_ACCION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DET_PLAN_ACCION_RAI"]);
                        o_Data.MEDIDAS = DataUtil.ObjectToStringTryParse(dr["MEDIDAS"]);
                        o_Data.CAUSAS = DataUtil.ObjectToStringTryParse(dr["CAUSAS"]);
                        o_Data.FECHA_INICIO_PLAN = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_Data.FECHA_TERMINO_PLAN = DataUtil.ObjectToStringTryParse(dr["FECHA_TERMINO"]);
                        o_Data.RESPONSABLE = DataUtil.ObjectToStringTryParse(dr["RESPONSABLE"]);
                        l_PlanAccion.Add(o_Data);
                    }
                    o_PlanAccion.l_T_GEND_PLAN_ACCION_RAI = l_PlanAccion;

                    List<T_GEND_ARCHIVO_PLAN_ACCION_RAI> l_Archivo = new List<T_GEND_ARCHIVO_PLAN_ACCION_RAI>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_ARCHIVO_PLAN_ACCION_RAI o_Data = new T_GEND_ARCHIVO_PLAN_ACCION_RAI();
                        o_Data.ID_ARCHIVO_PLAN_ACCION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_PLAN_ACCION_RAI"]);
                        o_Data.ID_DET_PLAN_ACCION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_DET_PLAN_ACCION_RAI"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        l_Archivo.Add(o_Data);
                    }
                    o_PlanAccion.l_T_GEND_ARCHIVO_PLAN_ACCION_RAI = l_Archivo;

                    cn.Close();

                    return o_PlanAccion;
                }
            }
        }

    }
}
