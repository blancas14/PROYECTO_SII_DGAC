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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_PROCESO_CERTIFICACION_DA : BaseConexion
    {

        public T_GENM_PERSONA_JURIDICA prd_Select_EmpresaPresolicitud(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Datos_Proceso_solicitud", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XPERSONAJURIDICA.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Solictante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_JURIDICA obj_PersonaJuridca = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_PersonaJuridca = new T_GENM_PERSONA_JURIDICA();
                        obj_PersonaJuridca.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_PersonaJuridca.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString().Trim()));
                        obj_PersonaJuridca.RUC = dr["RUC"].ToString().Trim();
                        obj_PersonaJuridca.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_PersonaJuridca.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        obj_PersonaJuridca.DIRECCION_COMPLETA = dr["DIRECCION"].ToString().Trim();
                        obj_PersonaJuridca.FLG_DEPENDENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DEPENDENCIA"].ToString().Trim()));
                        obj_PersonaJuridca.XPERSONAJURIDICA_DEPEN = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_DEPEND"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_PersonaJuridca.RAZON_SOCIAL_DEPEN = dr["RAZON_SOCIAL_DEPEN"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_PersonaJuridca;


                }
            }
        }

        public Dictionary<string, object> prd_Insert_InicioProceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_insert_InicioProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oProcesoCertificacion.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oProcesoCertificacion.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Subclasifica_Cert_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectNullToString(CShrapEncryption.DecryptStringReturnNull(oProcesoCertificacion.XID_SUBCLASIFICA_CERT_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = oProcesoCertificacion.MATRICULA_AERONAVE == null ? "" : oProcesoCertificacion.MATRICULA_AERONAVE.ToString().Trim();
                    cmd.Parameters.Add("In_Fase", OracleDbType.Varchar2, ParameterDirection.Input).Value = "1";
                    //cmd.Parameters.Add("In_Id_Estado_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XESTADO_CERTIFICACION, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.RESOLUCION_DIRECTORIAL);
                    //cmd.Parameters.Add("In_Nro_certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NRO_CERTIFICADO;
                    //cmd.Parameters.Add("In_Flg_opspecs", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_OPSPECS).ToString();
                    //cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DIRECCION_CERTIFICACION.ToUpper();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oProcesoCertificacion.OBSERVACION_PROCESO == null ? "" : oProcesoCertificacion.OBSERVACION_PROCESO.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Tupa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oProcesoCertificacion.XID_TUPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inicial", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_INICIO_PROCESO;
                    //cmd.Parameters.Add("In_Fecha_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CERTIFICADO;
                    //cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOMBRE_BASE_PRINCIPAL.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oProcesoCertificacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oProcesoCertificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oProcesoCertificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Certificacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    //cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CADUCIDAD;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());
                    result.Add("Id_Certificacion", CShrapEncryption.EncryptString(cmd.Parameters[15].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public List<T_GEND_PROCESO_CERTIFICACION> prd_sel_pag_ProcesoEmpresa(string objFaseCertificacion, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Select_EmpresaProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_FaseCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = objFaseCertificacion.Trim().Length==0?"0" : CShrapEncryption.DecryptString(objFaseCertificacion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_RazonSocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = objRazonSocial==null?"":objRazonSocial.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Empresas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new List<T_GEND_PROCESO_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO = dr["DESC_GIRO"].ToString().Trim() + " " + dr["STR_RAP"].ToString().Trim(); 
                            if(dr["SUBCLASIFICACION_GIRO"].ToString().Trim() != "")
                                o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO += " (" + dr["SUBCLASIFICACION_GIRO"].ToString().Trim() + ")";
                            if (dr["MATRICULA_AERONAVE"].ToString().Trim() != "")
                                o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO += " MATRICULA DE AERONAVE " + dr["MATRICULA_AERONAVE"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = DataUtil.DateToStrDMY(dr["FEC_INICIO_PROCESO"]);
                        //o_GEND_PROCESO_CERTIFICACION.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_GEND_PROCESO_CERTIFICACION.USUARIO_CREADOR = DataUtil.ObjectToString(dr["USUARIO_CREADOR"]);
                        o_GEND_PROCESO_CERTIFICACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_PROCESO_CERTIFICACION.ORDEN_FASE = dr["ORDEN"].ToString();

                        o_GEND_PROCESO_CERTIFICACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_PROCESO_EMPRESA.Add(o_GEND_PROCESO_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GEND_PROCESO_EMPRESA;
                }
            }
        }

        public List<T_GEND_PROCESO_CERTIFICACION> prd_sel_pag_ProcesoEmpresaRepo(string objFaseCertificacion, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Select_EmpresaProcesoRepo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_FaseCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = objFaseCertificacion.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(objFaseCertificacion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_RazonSocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = objRazonSocial == null ? "" : objRazonSocial.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Empresas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new List<T_GEND_PROCESO_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO = dr["DESC_GIRO"].ToString().Trim() + " " + dr["STR_RAP"].ToString().Trim();
                        if (dr["SUBCLASIFICACION_GIRO"].ToString().Trim() != "")
                            o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO += " (" + dr["SUBCLASIFICACION_GIRO"].ToString().Trim() + ")";
                        if (dr["MATRICULA_AERONAVE"].ToString().Trim() != "")
                            o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO += " MATRICULA DE AERONAVE " + dr["MATRICULA_AERONAVE"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = DataUtil.DateToStrDMY(dr["FEC_INICIO_PROCESO"]);
                        o_GEND_PROCESO_CERTIFICACION.USUARIO_CREADOR = DataUtil.ObjectToString(dr["USUARIO_CREADOR"]);
                        o_GEND_PROCESO_CERTIFICACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_PROCESO_CERTIFICACION.ORDEN_FASE = dr["ORDEN"].ToString();

                        o_GEND_PROCESO_CERTIFICACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_PROCESO_EMPRESA.Add(o_GEND_PROCESO_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GEND_PROCESO_EMPRESA;
                }
            }
        }

        public T_GEND_PROCESO_CERTIFICACION prd_det_InicioProceso (T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_det_EmpresaProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Proceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PROCESO_CERTIFICACION obj_TGEND_PROCESO_CERTIFICACION = null;
                    //OBTENEMOS DETALLES DEL PROCESO DE CERTIFICACION
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        obj_TGEND_PROCESO_CERTIFICACION.ID_PROCESO_CERTIFICACION = 0;
                        obj_TGEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_FASE_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = Convert.ToDateTime(dr["FEC_INICIO_PROCESO"]);
                        obj_TGEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = dr["OBSERVACION_PROCESO"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGEND_PROCESO_CERTIFICACION.XID_TUPA = CShrapEncryption.EncryptStringReturnNull(dr["ID_TUPA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_SUBCLASIFICA_CERT_GIRO = CShrapEncryption.EncryptStringReturnNull(dr["ID_SUBCLASIFICA_CERT_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.MATRICULA_AERONAVE = dr["MATRICULA_AERONAVE"].ToString().Trim();
                    }

                    //OBTENEMOS LA RAP
                    var STR_RAP = "";
                    foreach(DataRow dr in ds.Tables[1].Rows)
                    {
                        STR_RAP = STR_RAP + CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey) + ",";
                    }

                    if (DataUtil.NullString(STR_RAP).Length>0)
                        obj_TGEND_PROCESO_CERTIFICACION.XRAP = STR_RAP.Substring(0, STR_RAP.Trim().Length - 1);
                    else
                        obj_TGEND_PROCESO_CERTIFICACION.XRAP = "";

                    //OBTENEMOS LA HABILITACION
                    var STR_HABILITACION = "";
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        STR_HABILITACION = STR_HABILITACION + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey) + ",";
                    }

                    if (DataUtil.NullString(STR_HABILITACION).Length > 0)
                        obj_TGEND_PROCESO_CERTIFICACION.XHABILITACION = STR_HABILITACION.Substring(0, STR_HABILITACION.Trim().Length - 1);
                    else
                        obj_TGEND_PROCESO_CERTIFICACION.XHABILITACION = "";

                    

                    cn.Close();
                    return obj_TGEND_PROCESO_CERTIFICACION;
                }
            }
        }


        public T_GEND_PROCESO_CERTIFICACION prd_DetalleCab_Proceso(T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_DetalleCab_Proceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_HPersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contactos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Grupo_Asignado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PROCESO_CERTIFICACION obj_TGEND_PROCESO_CERTIFICACION = null;
                    //OBTENEMOS DETALLES DEL PROCESO DE CERTIFICACION
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        obj_TGEND_PROCESO_CERTIFICACION.ID_PROCESO_CERTIFICACION = 0;
                        obj_TGEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_FASE_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DIRECCION_ALTERNATIVA = dr["DIRECCION_ALTERNATIVA"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.EMAIL = dr["EMAIL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.TELEFONO1 = dr["TELEFONO1"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.TELEFONO2 = dr["TELEFONO2"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DESC_SUBGIRO = dr["DESC_SUBGIRO"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = Convert.ToDateTime(dr["FEC_INICIO_PROCESO"]);
                        obj_TGEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = dr["OBSERVACION_PROCESO"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGEND_PROCESO_CERTIFICACION.CODIGO_TUPA = dr["CODIGO_TUPA"].ToString().Trim();
                    }

                    //LISTAMOS LOS CONTACTOS
                    List<T_GENM_CONTACTO_CERTIFICACION> l_GEND_CONTATO_PROCESO = new List<T_GENM_CONTACTO_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_CONTACTO_CERTIFICACION o_TGENM_CONTACTO = new T_GENM_CONTACTO_CERTIFICACION();
                        o_TGENM_CONTACTO.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRE_CONTACTO = dr["NOMBRE_CONTACTO"].ToString().Trim();
                        o_TGENM_CONTACTO.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.CARGO = dr["DESC_CARGO"].ToString().Trim();
                        l_GEND_CONTATO_PROCESO.Add(o_TGENM_CONTACTO);
                    }

                    //LISTA GRUPO DE TRABAJO
                    List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF = new List<T_GEND_ASIG_INSPECTOR_CERTIF>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_ASIG_INSPECTOR_CERTIF o_T_GEND_ASIG_INSPECTOR_CERTIF = new T_GEND_ASIG_INSPECTOR_CERTIF();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        //o_T_GEND_ASIG_INSPECTOR_CERTIF.XNUMERODOC = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XDESCOORDINACION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.STR_FLG_JPC = Convert.ToInt16(dr["FLG_JPC"].ToString())==1?"X":"";
                        l_GEND_ASIG_INSPECTOR_CERTIF.Add(o_T_GEND_ASIG_INSPECTOR_CERTIF);
                    }

                    //OBTENEMOS LA RAP
                    var STR_RAP = "";
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        STR_RAP = STR_RAP + "," + dr[2].ToString().Trim();
                    }
                    if (STR_RAP.Trim().Length > 0)
                        obj_TGEND_PROCESO_CERTIFICACION.XRAP = STR_RAP.Substring(1);
                    else
                        obj_TGEND_PROCESO_CERTIFICACION.XRAP = "";

                    //OBTENEMOS LA HABILITACION
                    var STR_HABILITACION = "";
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        STR_HABILITACION = STR_HABILITACION + "," + dr[2].ToString().Trim();
                    }
                    if (STR_HABILITACION.Trim().Length > 0)
                        obj_TGEND_PROCESO_CERTIFICACION.XHABILITACION = STR_HABILITACION.Substring(1);
                    else
                        obj_TGEND_PROCESO_CERTIFICACION.XHABILITACION = "";
                    

                    cn.Close();

                    obj_TGEND_PROCESO_CERTIFICACION.l_GEND_CONTATO_PROCESO = l_GEND_CONTATO_PROCESO;
                    obj_TGEND_PROCESO_CERTIFICACION.l_GEND_ASIG_INSPECTOR_CERTIF = l_GEND_ASIG_INSPECTOR_CERTIF;


                    return obj_TGEND_PROCESO_CERTIFICACION;
                }
            }
        }


        public Dictionary<string, object> prd_AprobarFase(T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_AprobarFase", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO);

                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_PROCESO_CERTIFICACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_PROCESO_CERTIFICACION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_PROCESO_CERTIFICACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_PROCESO_CERTIFICACION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }

        //Actualizamos el Proceso de Certificación (GENERAMOS HISTORICOS)

        public Dictionary<string, object> prd_Update_InicioProceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_update_InicioProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oProcesoCertificacion.XID_PROCESO_CERTIFICACION, VariablesWeb.AuthKey));   
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oProcesoCertificacion.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oProcesoCertificacion.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Subclasifica_Cert_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectNullToString(CShrapEncryption.DecryptStringReturnNull(oProcesoCertificacion.XID_SUBCLASIFICA_CERT_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectNullToString(oProcesoCertificacion.MATRICULA_AERONAVE);
                    cmd.Parameters.Add("In_Fase", OracleDbType.Varchar2, ParameterDirection.Input).Value = "1";
                    //cmd.Parameters.Add("In_Id_Estado_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XESTADO_CERTIFICACION, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.RESOLUCION_DIRECTORIAL);
                    //cmd.Parameters.Add("In_Nro_certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NRO_CERTIFICADO;
                    //cmd.Parameters.Add("In_Flg_opspecs", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_OPSPECS).ToString();
                    //cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DIRECCION_CERTIFICACION.ToUpper();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oProcesoCertificacion.OBSERVACION_PROCESO == null ? "" : oProcesoCertificacion.OBSERVACION_PROCESO.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Tupa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oProcesoCertificacion.XID_TUPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inicial", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_INICIO_PROCESO;
                    //cmd.Parameters.Add("In_Fecha_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CERTIFICADO;
                    //cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOMBRE_BASE_PRINCIPAL.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oProcesoCertificacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oProcesoCertificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oProcesoCertificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Certificacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    //cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CADUCIDAD;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    result.Add("Id_Certificacion", CShrapEncryption.EncryptString(cmd.Parameters[16].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }


        public Dictionary<string, object> prd_Remove_Proceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_remove_EliminarProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oProcesoCertificacion.XID_PROCESO_CERTIFICACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oProcesoCertificacion.XFEC_INICIO_PROCESO);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(oProcesoCertificacion.OBSERVACION_PROCESO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oProcesoCertificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oProcesoCertificacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public T_GEND_PROCESO_CERTIFICACION prd_DetalleCab_Certificacion(T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_DetalleCab_Certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_HPersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contactos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Grupo_Asignado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PROCESO_CERTIFICACION obj_TGEND_PROCESO_CERTIFICACION = null;
                    //OBTENEMOS DETALLES DEL PROCESO DE CERTIFICACION
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        obj_TGEND_PROCESO_CERTIFICACION.ID_PROCESO_CERTIFICACION = 0;
                        obj_TGEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_FASE_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DIRECCION_ALTERNATIVA = dr["DIRECCION_ALTERNATIVA"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.EMAIL = dr["EMAIL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.TELEFONO1 = dr["TELEFONO1"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.TELEFONO2 = dr["TELEFONO2"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_PROCESO_CERTIFICACION.DESC_GIRO = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = Convert.ToDateTime(dr["FEC_INICIO_PROCESO"]);
                        obj_TGEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = dr["OBSERVACION_PROCESO"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    //LISTAMOS LOS CONTACTOS
                    List<T_GENM_CONTACTO_CERTIFICACION> l_GEND_CONTATO_PROCESO = new List<T_GENM_CONTACTO_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_CONTACTO_CERTIFICACION o_TGENM_CONTACTO = new T_GENM_CONTACTO_CERTIFICACION();
                        o_TGENM_CONTACTO.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.NOMBRE_CONTACTO = dr["NOMBRE_CONTACTO"].ToString().Trim();
                        o_TGENM_CONTACTO.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.CARGO = dr["DESC_CARGO"].ToString().Trim();
                        l_GEND_CONTATO_PROCESO.Add(o_TGENM_CONTACTO);
                    }

                    //LISTA GRUPO DE TRABAJO
                    List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF = new List<T_GEND_ASIG_INSPECTOR_CERTIF>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_ASIG_INSPECTOR_CERTIF o_T_GEND_ASIG_INSPECTOR_CERTIF = new T_GEND_ASIG_INSPECTOR_CERTIF();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        //o_T_GEND_ASIG_INSPECTOR_CERTIF.XNUMERODOC = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.XDESCOORDINACION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GEND_ASIG_INSPECTOR_CERTIF.STR_FLG_JPC = Convert.ToInt16(dr["FLG_JPC"].ToString()) == 1 ? "X" : "";
                        l_GEND_ASIG_INSPECTOR_CERTIF.Add(o_T_GEND_ASIG_INSPECTOR_CERTIF);
                    }

                    //OBTENEMOS LA RAP
                    var STR_RAP = "";
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        STR_RAP = STR_RAP + "," + dr[2].ToString().Trim();
                    }
                    if (STR_RAP.Trim().Length > 0)
                        obj_TGEND_PROCESO_CERTIFICACION.XRAP = STR_RAP.Substring(1);
                    else
                        obj_TGEND_PROCESO_CERTIFICACION.XRAP = "";

                    //OBTENEMOS LA HABILITACION
                    var STR_HABILITACION = "";
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        STR_HABILITACION = STR_HABILITACION + "," + dr[2].ToString().Trim();
                    }
                    if (STR_HABILITACION.Trim().Length > 0)
                        obj_TGEND_PROCESO_CERTIFICACION.XHABILITACION = STR_HABILITACION.Substring(1);
                    else
                        obj_TGEND_PROCESO_CERTIFICACION.XHABILITACION = "";

                    cn.Close();

                    obj_TGEND_PROCESO_CERTIFICACION.l_GEND_CONTATO_PROCESO = l_GEND_CONTATO_PROCESO;
                    obj_TGEND_PROCESO_CERTIFICACION.l_GEND_ASIG_INSPECTOR_CERTIF = l_GEND_ASIG_INSPECTOR_CERTIF;

                    T_MAE_FASE_CERTIFICACION o_MAE_FASE_CERTIFICACION = null;
                    List<T_MAE_FASE_CERTIFICACION> L_MAE_FASE_CERTIFICACION = new List<T_MAE_FASE_CERTIFICACION>();
                    //ORDEN DE FASE DE CERTIFICACION
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        o_MAE_FASE_CERTIFICACION = new T_MAE_FASE_CERTIFICACION();
                        o_MAE_FASE_CERTIFICACION.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_FASE_CERTIFICACION"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_FASE_CERTIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_MAE_FASE_CERTIFICACION.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString());
                        o_MAE_FASE_CERTIFICACION.DESCRIPCION_CORTA = dr["DESCRIPCION_CORTA"].ToString();
                        L_MAE_FASE_CERTIFICACION.Add(o_MAE_FASE_CERTIFICACION);
                    }

                    obj_TGEND_PROCESO_CERTIFICACION.l_Orden_Fase = L_MAE_FASE_CERTIFICACION;




                    return obj_TGEND_PROCESO_CERTIFICACION;
                }
            }
        }

        public T_GEND_PROCESO_CERTIFICACION prd_DetalleCab_Corta (string xid_proceso_certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_DetalleCab_Corta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_proceso_certificacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Proceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PROCESO_CERTIFICACION obj_TGEND_PROCESO_CERTIFICACION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        obj_TGEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.ORDEN_FASE = dr["ORDEN"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.FASE_CERTIFICACION_ACTUAL = dr["FASE_CERTIFICACION_ACTUAL"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                        obj_TGEND_PROCESO_CERTIFICACION.DESC_PROCESO = dr["DESC_GIRO"].ToString().Trim() + "  /  " + dr["STR_RAP"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TGEND_PROCESO_CERTIFICACION;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_HCERTIF_TIMELINE(string XID_CERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_INSERT_HCERTIF_TIMELINE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_CERTIFICACION, VariablesWeb.AuthKey);                    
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

        public List<T_GEND_PROCESO_CERTIFICACION> prd_sel_pag_TimeLine(string XID_CERTIDICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_TIME_LINE_CERTIFICACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_CERTIDICACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Proceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new List<T_GEND_PROCESO_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.XID_HCERTIFICACION = CShrapEncryption.EncryptString(dr["ID_HCERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.XID_HPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_HPERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.RUC = DataUtil.NullString(dr["RUC"].ToString());
                        o_GEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = DataUtil.NullString(dr["RAZON_SOCIAL"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.NOMBRE_COMERCIAL = DataUtil.NullString(dr["NOMBRE_COMERCIAL"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.ID_FASE_CERTIFICACION = Convert.ToInt32(dr["ID_FASE_CERTIFICACION"].ToString().Trim());
                        o_GEND_PROCESO_CERTIFICACION.XID_FASE_CERTIFICACION = DataUtil.NullString(dr["DESC_FASE"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.DESC_GIRO = DataUtil.NullString(dr["GIRO"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO = DataUtil.NullString(dr["GIRO"].ToString()).Trim() + " " + DataUtil.NullString(dr["STR_HRAP"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = Convert.ToDateTime(dr["FEC_INICIO_PROCESO"].ToString().Trim());
                        o_GEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = DataUtil.NullString(dr["OBSERVACION_PROCESO"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.FLG_NRO_CERTIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NRO_CERTIFICADO"].ToString().Trim()));
                        o_GEND_PROCESO_CERTIFICACION.ID_ESTADO_AUTO_CERT = Convert.ToInt32(dr["ID_ESTADO_AUTO_CERT"].ToString().Trim());
                        o_GEND_PROCESO_CERTIFICACION.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.NRO_CERTIFICADO = DataUtil.NullString(dr["NRO_CERTIFICADO"].ToString()).Trim();
                        o_GEND_PROCESO_CERTIFICACION.RESOLUCION_DIRECTORIAL = DataUtil.NullString(dr["RESOLUCION_DIRECTORIAL"].ToString()).Trim();

                        l_GEND_PROCESO_EMPRESA.Add(o_GEND_PROCESO_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GEND_PROCESO_EMPRESA;
                }
            }
        }

        public List<T_GEND_PROCESO_CERTIFICACION> prd_GetAll_ProcesoEmpresa(string objFaseCertificacion, string objRazonSocial)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_GetAll_EmpresaProceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_FaseCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = objFaseCertificacion.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(objFaseCertificacion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_RazonSocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(objRazonSocial);
                    cmd.Parameters.Add("Out_Cur_Empresas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new List<T_GEND_PROCESO_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                        o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PROCESO_CERTIFICACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.RUC = dr["RUC"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.DESC_PROCESO = dr["DESC_GIRO"].ToString().Trim() + " " + dr["STR_RAP"].ToString().Trim();
                        o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = DataUtil.DateToStrDMY(dr["FEC_INICIO_PROCESO"]);
                        o_GEND_PROCESO_CERTIFICACION.USUARIO_CREADOR = DataUtil.ObjectToString(dr["USUARIO_CREADOR"]);
                        o_GEND_PROCESO_CERTIFICACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_PROCESO_CERTIFICACION.ORDEN_FASE = dr["ORDEN"].ToString();

                        l_GEND_PROCESO_EMPRESA.Add(o_GEND_PROCESO_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GEND_PROCESO_EMPRESA;
                }
            }
        }

        public List<T_GENM_ADJUNTO_CERTIF> prd_TreeList_AdjuntoCertif(string xIdCertificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_TreeList_AdjuntoCertif", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xIdCertificacion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_AdjuntoCertif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_ADJUNTO_CERTIF> ListGenmAdjuntoCertif = new List<T_GENM_ADJUNTO_CERTIF>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ADJUNTO_CERTIF oGenmAdjuntoCertif = new T_GENM_ADJUNTO_CERTIF();
                        oGenmAdjuntoCertif.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_FASE_CERTIFICACION"]), VariablesWeb.AuthKey);
                        oGenmAdjuntoCertif.XID_ADJUNTO_CERTIF = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ADJUNTO_CERTIF"]), VariablesWeb.AuthKey);
                        oGenmAdjuntoCertif.DESC_ADJUNTO = DataUtil.ObjectToString(dr["DESC_ADJUNTO"]);
                        oGenmAdjuntoCertif.NOM_FILE = DataUtil.ObjectToString(dr["NOM_FILE"]);

                        ListGenmAdjuntoCertif.Add(oGenmAdjuntoCertif);
                    }

                    cn.Close();

                    return ListGenmAdjuntoCertif;
                }
            }
        }

        public List<T_GEND_HADJUNTO_ITEM_CERTIF> prd_TreeList_HAdjItemCertif(string xIdCertificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_TreeList_HAdjItemCertif", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xIdCertificacion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_HAdjItemCertif", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GEND_HADJUNTO_ITEM_CERTIF> ListGendHAdjuntoItemCertif = new List<T_GEND_HADJUNTO_ITEM_CERTIF>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_HADJUNTO_ITEM_CERTIF oGendHAdjuntoItemCertif = new T_GEND_HADJUNTO_ITEM_CERTIF();
                        oGendHAdjuntoItemCertif.XID_HADJUNTO_ITEM = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_HADJUNTO_ITEM"]), VariablesWeb.AuthKey);
                        oGendHAdjuntoItemCertif.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGendHAdjuntoItemCertif.XID_FASE_CERTIFICACION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_FASE_CERTIFICACION"]), VariablesWeb.AuthKey);                        
                        oGendHAdjuntoItemCertif.DESC_ADJUNTO = DataUtil.ObjectToString(dr["DESC_ADJUNTO"]);
                        oGendHAdjuntoItemCertif.NOM_FILE = DataUtil.ObjectToString(dr["NOM_FILE"]);

                        ListGendHAdjuntoItemCertif.Add(oGendHAdjuntoItemCertif);
                    }

                    cn.Close();

                    return ListGendHAdjuntoItemCertif;
                }
            }
        }
    }
}
