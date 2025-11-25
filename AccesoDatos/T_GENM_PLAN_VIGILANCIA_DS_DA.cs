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
    public class T_GENM_PLAN_VIGILANCIA_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_PLAN_VIGILANCIA_DS> prd_sel_pag_plan_vigilancia_ds(string XID_DIRECCION_COORDINACION, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_plan_vigilancia_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia_DS = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigilancia_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_Genm_Plan_Vigilancia_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION_ANO = dr["DESCRIPCION_ANO"].ToString().Trim();
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                        o_T_Genm_Plan_Vigilancia_DS.XFLG_ESTADO = (o_T_Genm_Plan_Vigilancia_DS.FLG_ESTADO) ? "ACTIVO" : "INACTIVO";
                        o_T_Genm_Plan_Vigilancia_DS.FECHA_LIMITE_MODIFICACION = Convert.ToDateTime(dr["FECHA_LIMITE_MODIFICACION"]);
                        o_T_Genm_Plan_Vigilancia_DS.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim());
                        o_T_Genm_Plan_Vigilancia_DS.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Plan_Vigilancia_DS.Add(o_T_Genm_Plan_Vigilancia_DS);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_det_plan_vigilancia_ds(string XID_PLAN_VIGILANCIA_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_plan_vigilancia_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigilancia_DS.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.XID_ESTADO_PLANVIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLANVIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION_ANO = dr["DESCRIPCION_ANO"].ToString();
                        o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION = dr["XFECHA_LIMITE_MODIFICACION"].ToString();
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_plan_vigilancia_ds(T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_plan_vigilancia_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigilancia_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.XID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Estado_PlanVigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigilancia_DS.XID_ESTADO_PLANVIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigilancia_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Limite_Modifi", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.FECHA_LIMITE_MODIFICACION);
                    cmd.Parameters.Add("Out_Id_Plan_Vigilancia_DS", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Id_Plan_Vigilancia_DS", cmd.Parameters[12].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_act_plan_vigilancia_ds(T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_plan_vigilancia_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigilancia_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigilancia_DS.XID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Estado_PlanVigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigilancia_DS.XID_ESTADO_PLANVIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigilancia_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Limite_Modifi", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.FECHA_LIMITE_MODIFICACION);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_insp_x_coordi(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_insp_x_coordi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_Genm_Usuario = new T_GENM_USUARIO();
                        o_T_Genm_Usuario.LOGIN = dr["LOGIN"].ToString();
                        l_T_Genm_Usuario.Add(o_T_Genm_Usuario);
                    }

                    cn.Close();
                    return l_T_Genm_Usuario;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_prepara_reporte()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_prepara_reporte", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Coordinacion_Tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_Anual = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Estado_Plan_Vigi_Anual.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_T_Genm_Coordinacion_Tecnica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_T_Mae_Estado_Plan_Vigi_Anual;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public BEReporteVigilancia prd_rpt_vigi_general(int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_rpt_vigi_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteVigilancia BEReporteVigilancia = new BEReporteVigilancia();

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = "Plan de Vigilancia Anual - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = 0,
                                XNOMBRECOMPLETO = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = l_T_Genm_Plan_Vigilancia;
                    BEReporteVigilancia.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    BEReporteVigilancia.l_T_Genm_Inspector = l_T_Genm_Inspector;

                    cn.Close();
                    return BEReporteVigilancia;
                }
            }
        }


        public BEReporteVigilancia prd_rpt_vigi_general_Inspector(int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_rpt_vigi_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteVigilancia BEReporteVigilancia = new BEReporteVigilancia();

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = "Plan de Vigilancia Anual - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = 0,
                                XNOMBRECOMPLETO = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = l_T_Genm_Plan_Vigilancia;
                    BEReporteVigilancia.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    BEReporteVigilancia.l_T_Genm_Inspector = l_T_Genm_Inspector;

                    cn.Close();
                    return BEReporteVigilancia;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_general_ds(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Estado_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_reporte_general_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_EstadoPlanVigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_EstadoPlanVigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = dr["DESCRIPCION"].ToString().Trim()
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_EstadoPlanVigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_general_ds_Inspector(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Estado_Plan_Vigilancia_DS, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_gener_Insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Inspectores", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_cumplimiento_ds22222(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Estado_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_rpt_cumplimiento_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspecciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspeccion.Add(
                            new T_GENM_INSPECCION()
                            {
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                OBSERVACION = dr["OBSERVACION"].ToString(),
                                ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]),
                                ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]),
                                ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]),
                                FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]),
                                FECHA_INSPECCION = Convert.ToDateTime(dr["FECHA_INSPECCION"]),
                                ID_LUGAR_INICIO = Convert.ToInt32(dr["ID_LUGAR_INICIO"]),
                                ID_LUGAR_FIN = Convert.ToInt32(dr["ID_LUGAR_FIN"]),
                                FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"])),
                                ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]),
                                ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]),
                                ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]),
                                ID_DEPARTAMENTO = dr["ID_DEPARTAMENTO"].ToString(),
                                ID_PROVINCIA = dr["ID_PROVINCIA"].ToString(),
                                ID_DISTRITO = dr["ID_DISTRITO"].ToString(),
                                ID_PAIS = Convert.ToInt32(dr["ID_PAIS"]),
                                ID_MATRICULA = Convert.ToInt32(dr["ID_MATRICULA"]),
                                ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]),
                                FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"])),
                                ID_TIPO_LUGAR = Convert.ToInt32(dr["ID_TIPO_LUGAR"]),
                                ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]),
                                FLG_VALIDAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VALIDAR"])),
                                DNI = dr["DNI"].ToString(),
                                ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"])
                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_cumplimiento_ds(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_ct_giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_plan_mensual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Habilitacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_ct_giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_ct_giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    /*List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }*/

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_Reporte(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);



                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_navega(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_navega", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim()
                            }
                        );


                        //o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                        //                                         + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                        //                                         + " OACI: " + dr["OACI"].ToString().Trim()
                        //                                         + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        //o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        //o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                        //                    + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                        //                    + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString().Trim(), VariablesWeb.AuthKey)
                        //                    + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                        //                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        //l_T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_Persona_Juridica_Navegacion_Reporte()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_per_cer_giro_navega", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }


        public List<T_GENM_PERSONA_JURIDICA> prd_select_Persona_Juridica_Aerodromo_Reporte(int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_pj_rpt_gener_aerdro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_PersJur_Aerodromo_Reporte_Cumpl(int In_Id_Plan_Vigilancia, int In_Id_Giro, int In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_PerJur_repor_cumpl", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    //l_T_Genm_Persona_Juridica.Add(
                    //        new T_GENM_PERSONA_JURIDICA()
                    //        {
                    //            XPERSONAJURIDICA = "0",
                    //            RAZON_SOCIAL = "TODOS"
                    //        }
                    //    );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_PersJur_Aerodromo_Reporte_Cumpl_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Giro, int In_Id_Habilitacion, int In_Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_PerJur_repor_cumpl_Ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    //l_T_Genm_Persona_Juridica.Add(
                    //        new T_GENM_PERSONA_JURIDICA()
                    //        {
                    //            XPERSONAJURIDICA = "0",
                    //            RAZON_SOCIAL = "TODOS"
                    //        }
                    //    );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_PersJur_Navegacion_Reporte_Cumpl_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Giro, int In_Id_Habilitacion, int In_Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_PeJur_rep_cump_Nav_ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    //l_T_Genm_Persona_Juridica.Add(
                    //        new T_GENM_PERSONA_JURIDICA()
                    //        {
                    //            XPERSONAJURIDICA = "0",
                    //            RAZON_SOCIAL = "TODOS"
                    //        }
                    //    );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_PersJur_avsec_Reporte_Cumpl(int In_Id_Plan_Vigilancia, int In_Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_PerJur_repor_cumpl_Avs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Ciudad;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    //l_T_Genm_Persona_Juridica.Add(
                    //        new T_GENM_PERSONA_JURIDICA()
                    //        {
                    //            XPERSONAJURIDICA = "0",
                    //            RAZON_SOCIAL = "TODOS"
                    //        }
                    //    );



                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_PersJur_avsec_Reporte_Cumpl_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Ciudad, int In_Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_PJ_repor_cumpl_Avs_Inp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    //l_T_Genm_Persona_Juridica.Add(
                    //        new T_GENM_PERSONA_JURIDICA()
                    //        {
                    //            XPERSONAJURIDICA = "0",
                    //            RAZON_SOCIAL = "TODOS"
                    //        }
                    //    );



                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }



        public List<T_GENM_PERSONA_JURIDICA> prd_select_PersJur_Aerodromo_Reporte_Cumpl_Navegacion(int In_Id_Plan_Vigilancia, int In_Id_Giro, int In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_PerJur_repor_cumpl_Nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Plan_Vigilancia;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    //l_T_Genm_Persona_Juridica.Add(
                    //        new T_GENM_PERSONA_JURIDICA()
                    //        {
                    //            XPERSONAJURIDICA = "0",
                    //            RAZON_SOCIAL = "TODOS"
                    //        }
                    //    );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }



        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_cumplimiento_Navegacion(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_ct_giro, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_PlaMe_NavAer", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_ct_giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_ct_giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"])
                            }
                        );
                    }

                    /*List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }*/

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_cumplimiento_Avsec(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_Ciudad, string Id_Pais, string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_PlaMe_Avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Pais;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_hABILITACION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    /*List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }*/

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_general_ds_Avsec(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Estado_Plan_Vigilancia_DS, string Id_Giro, string Id_Habilitacion, string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_generalAvsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                ID_PAIS = DataUtil.ObjectToIntTryParse(dr["ID_PAIS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_EstadoPlanVigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_EstadoPlanVigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = dr["DESCRIPCION"].ToString().Trim()
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_T_Genm_Ciudad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_EstadoPlanVigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_general_ds_Navegacion(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Estado_Plan_Vigilancia_DS, string Id_Coordinacion_Tecnica, string Id_Aerodromo/*, string Id_Ciudad*/)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_gen_Navegac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    //List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    //foreach (DataRow dr in ds.Tables[4].Rows)
                    //{
                    //    l_T_Genm_Ciudad.Add(
                    //        new T_GENM_CIUDAD()
                    //        {
                    //            ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                    //            ID_PAIS = DataUtil.ObjectToIntTryParse(dr["ID_PAIS"]),
                    //            DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                    //        }
                    //    );
                    //}

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_EstadoPlanVigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_EstadoPlanVigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = dr["DESCRIPCION"].ToString().Trim()
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_EstadoPlanVigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_general_ds_Aerodromo(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Estado_Plan_Vigilancia_DS, string Id_Coordinacion_Tecnica, string Id_Aerodromo, string Id_Helipuerto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_gen_Aerodro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    //List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    //foreach (DataRow dr in ds.Tables[4].Rows)
                    //{
                    //    l_T_Genm_Ciudad.Add(
                    //        new T_GENM_CIUDAD()
                    //        {
                    //            ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                    //            ID_PAIS = DataUtil.ObjectToIntTryParse(dr["ID_PAIS"]),
                    //            DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                    //        }
                    //    );
                    //}

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_EstadoPlanVigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_EstadoPlanVigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = dr["DESCRIPCION"].ToString().Trim()
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                       );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_EstadoPlanVigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_Inspector_ds_Aerodromo(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Inspector, string Id_Coordinacion_Tecnica, string Id_Aerodromo, string Id_Helipuerto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_pln_vig_inspe_Aerod", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Inspetor", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);
                        obj.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }



                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"])
                            }
                        );
                    }



                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Mae_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                SIGLA = DataUtil.ObjectToStringTryParse(dr["SIGLA"])
                            }


                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Mae_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_Inspector_ds_Navegacion(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Inspector, string Id_Coordinacion_Tecnica, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_pln_vig_inspe_Naveg", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Inspetor", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);
                        obj.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }



                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                //ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"])
                            }
                        );
                    }



                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Mae_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                SIGLA = DataUtil.ObjectToStringTryParse(dr["SIGLA"])
                            }


                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Mae_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }



        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_cumplimiento_Aerodromo(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_ct_giro, string Id_Aerodromo, string Id_Helipuerto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_PlaMe_Aerodr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("In_Id_ct_giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_ct_giro;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    /*List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }*/

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_cumplimiento_AerodromoPerJurdica(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_ct_giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_report_PM_Aerodr_PJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_ct_giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_ct_giro;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    /*List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }*/

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    //T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_rpt_gen_air_ope_ds(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_rpt_gen_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_pv_air_ope_insp_ds(string Id_Plan_Vigilancia_DS, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_rpt_pv_air_ope_insp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_insp_plan_vigilancia(int In_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insp_plan_vigilancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = In_Plan_Vigilancia;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_usuario.Add(
                            new T_GENM_USUARIO()
                            {
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_usuario;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_coord_air_ope_ds(int Id_Plan_Vigilancia_DS, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_rpt_coord_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"])
                            }
                       );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"])

                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_plan_mes_air_ope(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Giro, int Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_rpt_plan_mes_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }



                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_rpt_Vigi_Inspe_select_inspector(int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_reporte_select_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = 0,
                                XNOMBRECOMPLETO = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_Inspector_ds_Avsec(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_Coordinacion_Tecnica, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_pln_vig_inspe_Avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Inspetor", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);
                        obj.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                //RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Mae_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                SIGLA = DataUtil.ObjectToStringTryParse(dr["SIGLA"])
                            }


                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_T_Genm_Ciudad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Mae_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_Reporte_Cumplimiento_Aerodromos_Web(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Giro, int Id_Habilitacion, string Id_Aerodromo, string Id_Helipuerto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_Aerodro_cumpli", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_Reporte_Cumplimiento_Aerodromos_Web_Inspector(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Giro, int Id_Habilitacion, string Id_Aerodromo, string Id_Helipuerto, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_Aerodro_cumplInspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        obj.ID_INSPECTOR_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECTOR_CUMPLIDO"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_Reporte_Cumplimiento_Navegacion_Web(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Giro, int Id_Habilitacion, string Id_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_Navegac_cumpli", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    //cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_Reporte_Cumplimiento_Navegacion_Web_Inspector(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Giro, int Id_Habilitacion, string Id_Aerodromo, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_Navegac_cumplInspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    //cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Helipuerto;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        obj.ID_INSPECTOR_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECTOR_CUMPLIDO"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_Reporte_Cumplimiento_Avsec_Web(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, int Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_Avsec_cumpli", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_T_Genm_Ciudad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_Reporte_Cumplimiento_Avsec_Web_Inspector(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, int Id_Ciudad, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_report_Avsec_cumplinspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        obj.ID_INSPECTOR_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECTOR_CUMPLIDO"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_T_Genm_Ciudad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cump_inp_air_ope(int Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, int Id_Giro, int Id_Habilitacion, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_rpt_cump_inp_air_ope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.INSPECTOR_PROGRAMA = Convert.ToInt32(dr["ID_INSPECTOR_PROGRAMA"]);
                        obj.INSPECTOR_CUMPLE = Convert.ToInt32(dr["ID_INSPECTOR_CUMPLE"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }



                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_pv_aiop_mes_insp_ds(string Id_Plan_Vigilancia_DS, int Id_Inspector, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_rpt_pv_aiop_mes_insp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]),
                                OACI = DataUtil.ObjectToStringTryParse(dr["OACI"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_select_reporte_admin()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_reporte_admin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Coordinacion_Tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_Anual = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Estado_Plan_Vigi_Anual.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_T_Genm_Coordinacion_Tecnica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_T_Mae_Estado_Plan_Vigi_Anual;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_MAE_TIPO_INSPECTOR> prd_select_Tipo_Inspetor(string xid_coordinacion_tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_pag_tipo_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_coordinacion_tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_INSPECTOR> l_MAE_TIPO_INSPECTOR = new List<T_MAE_TIPO_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_INSPECTOR o_TMAE_TIPO_INSPECTOR = new T_MAE_TIPO_INSPECTOR();
                        o_TMAE_TIPO_INSPECTOR.XID_TIPO_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_INSPECTOR.DESC_CORTA = dr["DESC_CORTA"].ToString().Trim();
                        l_MAE_TIPO_INSPECTOR.Add(o_TMAE_TIPO_INSPECTOR);
                    }

                    cn.Close();
                    return l_MAE_TIPO_INSPECTOR;
                }
            }
        }

        public List<T_GENM_PLAN_VIGILANCIA_DS> prd_get_plan_vigilancia(string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_plan_vigilancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = "Plan de Vigilancia Anual - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigilancia;
                }
            }
        }


        public List<T_GENM_GIRO> prd_Get_Giro_Emp_Insp()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_Get_Giro_Emp_Insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_HABILITACION> prd_Get_HabilitacionGiro(string str_Giro, string str_coordinacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_Get_HabilitacionGiro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_Giro.Trim();
                    cmd.Parameters.Add("In_Str_Coordinacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_coordinacion.Trim();
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_HABILITACION> l_T_Genm_HABILITACION = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_HABILITACION.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_HABILITACION;
                }
            }
        }


        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_jur_vig_anual(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_per_jur_vig_anual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_jur_Coordinacion(string Id_Coordinacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_coord_tecnica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public T_GENM_PERSONA_JURIDICA prd_select_reporte_general_pj(int In_Id_Coordinacion, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_reporte_general_pj_coord", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Coordinacion.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Reporte_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Reporte_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_JURIDICA T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                    List<T_GENM_CERTIFICACION> l_T_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION obj = new T_GENM_CERTIFICACION();

                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.TIPO_GIRO = dr["GIRO"].ToString().Trim();
                        obj.TIPO_ESTADO_CERT = dr["TIPO_ESTADO"].ToString().Trim();
                        obj.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                        obj.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString().Trim();
                        obj.ID_CERTIFICACION = Convert.ToInt32(dr["ID_CERTIFICACION"]);

                        l_T_Genm_Certificacion.Add(obj);
                    }

                    List<T_GENM_AUTORIZACION> l_T_Genm_Autorizacion = new List<T_GENM_AUTORIZACION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_AUTORIZACION objAuto = new T_GENM_AUTORIZACION();

                        objAuto.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        objAuto.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString().Trim();
                        objAuto.TIPO_AUTORIZACION_ORIGEN = dr["TIPO_AUTORIZACION_ORIGEN"].ToString().Trim();
                        objAuto.TIPO_ESTADO = dr["TIPO_ESTADO"].ToString().Trim();
                        objAuto.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString().Trim();
                        objAuto.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString().Trim();

                        l_T_Genm_Autorizacion.Add(objAuto);
                    }



                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_CONTACTO> l_T_Genm_Contacto = new List<T_GENM_CONTACTO>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_CONTACTO objContacto = new T_GENM_CONTACTO();

                        objContacto.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        objContacto.ID_CONTACTO = Convert.ToInt32(dr["ID_CONTACTO"]);
                        objContacto.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        objContacto.NOMBRES = dr["NOMBRES"].ToString().Trim();
                        objContacto.APELLIDOS = dr["APELLIDOS"].ToString().Trim();
                        objContacto.CORREO = dr["CORREO"].ToString().Trim();
                        objContacto.CARGO_DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        objContacto.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        objContacto.DIRECCION = dr["DIRECCION"].ToString().Trim();

                        l_T_Genm_Contacto.Add(objContacto);
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION objHabilitacion = new T_GENM_HABILITACION();

                        objHabilitacion.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        objHabilitacion.ID_CERTIFICACION = Convert.ToInt32(dr["ID_CERTIFICACION"]);
                        objHabilitacion.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString();
                        l_T_Genm_Habilitacion.Add(objHabilitacion);
                    }


                    T_Genm_Persona_Juridica.ListaCertificacion = l_T_Genm_Certificacion;
                    T_Genm_Persona_Juridica.T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Persona_Juridica.ListaAutorizacion = l_T_Genm_Autorizacion;
                    T_Genm_Persona_Juridica.ListaContacto = l_T_Genm_Contacto;
                    T_Genm_Persona_Juridica.ListaHabilitacion = l_T_Genm_Habilitacion;

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_insp_gir_hab(string Id_Coordinacion_Tecnica, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_insp_gir_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_Inpector_Emp_Ds", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["XFECHA_INICIO"]),
                                XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["XFECHA_FIN"]),
                                FLG_RESPONSABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONSABLE"]))
                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])

                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Coordinacion_Tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }



                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_T_Genm_Coordinacion_Tecnica;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_Get_Report_Emp_Gir_Hab(string Id_Giro, string Str_Habilitacion, string str_coordinacion, string Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_Get_Report_Emp_Gir_Hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.Trim();
                    cmd.Parameters.Add("In_Str_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Habilitacion.Trim();
                    cmd.Parameters.Add("In_Str_Coordinacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_coordinacion.Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Anio.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tip_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Gir_Hab_PerJurd", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Casilla_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_MAE_TIPO_INSPECTOR_DS> l_Mae_Tipo_Inspector_Ds = new List<T_MAE_TIPO_INSPECTOR_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Mae_Tipo_Inspector_Ds.Add(
                            new T_MAE_TIPO_INSPECTOR_DS()
                            {
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR"]),
                                DESCRIPCION = dr["DESCRIPCION"].ToString(),

                            }
                        );
                    }


                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                XID_GIRO = dr["DESC_GIRO"].ToString(),
                                XID_HABILITACION = dr["DESC_HABILITACION"].ToString(),
                                XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString(),
                            }
                        );
                    }


                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_Genm_Asignacion_Inspectores = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Genm_Asignacion_Inspectores.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XINSPECTOR = dr["NOMBRES"].ToString(),

                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_Mae_Tipo_Inspector_Ds = l_Mae_Tipo_Inspector_Ds;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_Genm_Asignacion_Inspectores = l_Genm_Asignacion_Inspectores;


                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;

                }
            }
        }

        public List<T_GENM_USUARIO> prd_insp_planif_anual_vigi(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_insp_planif_anual_vigi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_usuario.Add(
                            new T_GENM_USUARIO()
                            {
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_usuario;
                }
            }
        }



        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_pv_air_ope_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_pv_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Estado_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }


                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_CERTIFICACION> l_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Genm_Certificacion.Add(
                            new T_GENM_CERTIFICACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Certificacion = l_Genm_Certificacion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_pv_air_ope_ds2(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Tip_Inspeccion, string Id_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_pv_air_ope_ds2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Estado_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;

                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tip_Inspeccion.Trim();

                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }


                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_CERTIFICACION> l_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Genm_Certificacion.Add(
                            new T_GENM_CERTIFICACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Certificacion = l_Genm_Certificacion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_get_TipInpeccion_Plan_Vigi_Anual(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_t_inspec_plan_vigi_anual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_T_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_ds.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Actividad_ds;
                }
            }
        }

        public List<T_MAE_MES> prd_mes_plan_vigi_anual_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_mes_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_Anual_ds;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Mes;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_inspector_plan_vigi_anual_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_inspec_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));


                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_Anual_ds.Trim();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Trim();
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_INSPECTOR> l_TGENM_TIPO_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_TGENM_TIPO_INSPECTOR.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOM_INSPECTOR"]),
                                XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_TGENM_TIPO_INSPECTOR;
                }
            }
        }


        public List<T_GENM_GIRO> prd_giro_plan_vigi_anual_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_giro_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_Anual_ds.Trim();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector.Trim();
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_GIRO> l_TGENM_GIRO = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_TGENM_GIRO.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_TGENM_GIRO;
                }
            }
        }

        public List<T_GENM_HABILITACION> prd_hab_plan_vigi_anual_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes, string Id_Inspector, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_hab_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_Anual_ds.Trim();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector.Trim();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_HABILITACION> l_TGENM_HABILITACION = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_TGENM_HABILITACION.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_TGENM_HABILITACION;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_Get_Report_Admin1(int Id_Coordinacion_Tecnica, int Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string

Id_Mes, string Id_Inspector, int Id_Giro, string Id_habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_plan_vigi_cumple", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigi_Anual_ds;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_Anual_ds.ToString

().Trim();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_habilitacion.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigi_Gir_Hab_Per", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tip_Ins_Tip_Act", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.INSPECTOR_PROGRAMA = Convert.ToInt32(dr["ID_INSPECTOR_PROGRAMA"]);
                        obj.INSPECTOR_CUMPLE = Convert.ToInt32(dr["ID_INSPECTOR_CUMPLE"]);
                        obj.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),

VariablesWeb.AuthKey);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                                XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey),
                                GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]),

VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_DS.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),

VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Gir_Hab_PerJur = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.DESCRIPCION_RAZON_SOCIAL = dr["DESCRIPCION_RAZON_SOCIAL"].ToString().Trim();

                        l_T_Genm_Plan_Vigi_Gir_Hab_PerJur.Add(obj);
                    }

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Tip_Ins_Tip_Act = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.XID_TIPO_ACTIVIDAD_DS = dr["DESCRIPCION"].ToString().Trim();

                        l_T_Genm_Plan_Vigi_Tip_Ins_Tip_Act.Add(obj);
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_T_Mae_Tipo_Actividad_DS;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Gir_Hab_PerJur = l_T_Genm_Plan_Vigi_Gir_Hab_PerJur;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Tip_Ins_Tip_Act = l_T_Genm_Plan_Vigi_Tip_Ins_Tip_Act;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }

        }

        public List<T_GENM_PLAN_VIGILANCIA_DS> prd_get_plan_vigilancia_Inspector(string Id_Coordinacion_Tecnica, string Id_id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_plan_vigilancia_Inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_id_Inspector.ToString().Trim());
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = "Plan de Vigilancia Anual - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigilancia;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_get_TipInpeccion_Plan_Vigi_Anual_Inspec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_t_plan_vigi_anual_inspec", cn))
                //prd_t_inspec_plan_vigi_anual
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_id_Inspector.ToString().Trim());
                    cmd.Parameters.Add("Out_Cur_T_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_ds.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Actividad_ds;
                }
            }
        }


        public List<T_MAE_MES> prd_mes_plan_vigi_anual_ds_inspec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                //using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_mes_plan_vigi_anual_ds", cn))
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_mes_plan_vigi_anual_ds_ins", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_Anual_ds.Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_id_Inspector.ToString().Trim());
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Mes;
                }
            }
        }


        public List<T_GENM_GIRO> prd_Get_Giro_Emp_Insp_2(string str_coordinacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_Get_Giro_Emp_Insp_2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_coordinacion.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public List<T_GENM_PLAN_VIGILANCIA_DS> prd_plan_vigi_general(int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_plan_vigi_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    
                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_PLAN_VIGILANCIA_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_PLAN_VIGILANCIA_DS.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim());
                        o_PLAN_VIGILANCIA_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_PLAN_VIGILANCIA_DS.DESCRIPCION_ANO = "Plan de Vigilancia Anual - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                        l_T_Genm_Plan_Vigilancia.Add(o_PLAN_VIGILANCIA_DS);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigilancia;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_reprograma_pv_ds(string Id_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_reprograma_pv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Plan_Viglancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]);               
                        obj.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]);            
                        obj.XID_PERSONA_JURIDICA =  DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        obj.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["TIPO_INSPECCION"]);
                        obj.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DES_GIRO"]);
                        obj.XID_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]);
                        
                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }
                    /*
                    List<T_GEND_ACTIVIDAD_DS> l_T_Gend_Actividad = new List<T_GEND_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Gend_Actividad.Add(
                            new T_GEND_ACTIVIDAD_DS()
                            {
                                ID_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_ACTIVIDAD_DS"]),                                
                                ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]),
                                DESC_MES = DataUtil.ObjectToStringTryParse(dr["MES"]),
                                NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["INSPECTOR"]),
                                XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]),
                                XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]),
                                XID_ESTADO_ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ESTADO_ACTIVIDAD"]),
                                DESC_ESTADO_ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["ESTADO_REPROGRAMACION"]),

                                XID_MES = DataUtil.ObjectToStringTryParse(dr["MESX"]),
                                XID_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["INSPECTORX"]),
                                X_FECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIOX"]),
                                X_FECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FINX"]),
                                DES_ESTADO_ACTIVIDAD_X = DataUtil.ObjectToStringTryParse(dr["ESTADO_ACTIVIDADX"]),
                                DESC_ESTADO_REPROGRMACION = DataUtil.ObjectToStringTryParse(dr["ESTADO_REPROGRAMACIONX"])

                            }
                        );
                    }
                    */

                    List<T_GEND_ACTIVIDAD_DS> l_T_Gend_Actividad = new List<T_GEND_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Gend_Actividad.Add(
                            new T_GEND_ACTIVIDAD_DS()
                            {                                
                                ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]),
                                DESC_MES = DataUtil.ObjectToStringTryParse(dr["MES_ESTADO"]),
                                DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DES_GIRO"]),
                                DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["TIPO_INSPECCION"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }


                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = "- PV - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Gend_Actividad = l_T_Gend_Actividad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_T_Genm_Plan_Vigilancia;
                    
                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_insp_discrep_ds(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Aerodromo, string In_Numero_Oficio, string Id_Estado, string Id_Chkbox_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_insp_discrep_ds", cn))
                {
                    
                    string Numero_Oficio = In_Numero_Oficio.Equals(string.Empty) == true ? "0" : In_Numero_Oficio;
                    string Estado_Discrep = Id_Estado.Equals(string.Empty) == true ? "0" : Id_Estado;
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;                    
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Estado_Discrep;
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Numero_Oficio.Trim();
                    cmd.Parameters.Add("In_Chk_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Id_Chkbox_Estado;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Discrepancia_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);
                        obj.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.DES_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                    (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        obj.XMATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REGISTRA"]);
                        obj.INSPECTOR_PROGRAMA = DataUtil.ObjectToStringTryParse(dr["INSPECTOR_PROGRAMA"]);
                        obj.XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_ACTIVIDAD"]);
                        obj.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        obj.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        l_T_Genm_Inspeccion.Add(obj);
                    }


                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCIONES = Convert.ToInt32(dr["ID_INSPECCION"]),
                                SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),                                
                                INSP_FIRMA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FIRMA_OFICIO"]),
                                USER_REGISTRA_OFICIO = DataUtil.ObjectToStringTryParse(dr["USER_REGISTRA_OFICIO"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Genm_Discrepancia.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                ID_DISCREPANCIA = Convert.ToInt32(dr["ID_DISCREPANCIA"]),
                                OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]),
                                NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]),
                                DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]),
                                DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]),
                                XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]),
                                XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]),
                                DESCRIPCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_COORDINACION"]),
                                DESCRIPCION_ESTADO_DISC = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]),
                                USUARIO_REG_DISCREP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REG_DISCREP"]),
                                DESCRIPCION_CRIPTICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia_Inspeccion = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Genm_Discrepancia_Inspeccion.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Oficio_Inspeccion = l_Genm_Oficio_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia_Inspeccion = l_Genm_Discrepancia_Inspeccion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_insp_avsec(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string In_Numero_Oficio, string Id_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_insp_avsec", cn))
                {
                    string Numero_Oficio = In_Numero_Oficio.Equals(string.Empty) == true ? "0" : In_Numero_Oficio;
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Numero_Oficio.Trim();
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Estado;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero_Oficio", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Descripcion", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    T_Genm_Plan_Vigilancia_DS.NUMERO_OFICIOS = cmd.Parameters[8].Value.ToString().Trim();
                    T_Genm_Plan_Vigilancia_DS.DESCRIPCION_ANO = cmd.Parameters[9].Value.ToString().Trim();

                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCIONES = Convert.ToInt32(dr["ID_INSPECCION"]),
                                SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),
                                INSP_FIRMA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FIRMA_OFICIO"]),
                                USER_REGISTRA_OFICIO = DataUtil.ObjectToStringTryParse(dr["USER_REGISTRA_OFICIO"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                DES_TIPO_ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_ACTIVIDAD"]),
                                DES_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DES_CIUDAD"]),
                                DESCRIPCION_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]),
                                DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                DES_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]),
                                DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]),
                                XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]),
                                XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]),
                                XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey),
                                XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Discrepancia.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                ID_DISCREPANCIA = Convert.ToInt32(dr["ID_DISCREPANCIA"]),
                                OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]),
                                NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]),
                                DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]),
                                DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]),
                                XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]),
                                XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]),
                                DESCRIPCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_COORDINACION"]),
                                DESCRIPCION_ESTADO_DISC = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]),
                                USUARIO_REG_DISCREP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REG_DISCREP"]),
                                DESCRIPCION_CRIPTICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"]),
                                ID_TIPO_INSP_AVSEC = Convert.ToInt32(dr["ID_TIPO_INSPECCION_AVSEC"]),
                                XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {                                
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) 
                            }
                        );
                    }

                    
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Oficio_Inspeccion = l_Genm_Oficio_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_Tipo_Inspeccion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_oficio_bases(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string In_Numero_Oficio, string Id_Tipo_Actividad, string Id_Estado, string Id_Chkbox_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_oficio_bases", cn))
                {

                    string Numero_Oficio = In_Numero_Oficio.Equals(string.Empty) == true ? "0" : In_Numero_Oficio;
                    string Estado_Discrep = Id_Estado.Equals(string.Empty) == true ? "0" : Id_Estado;

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;                    
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Actividad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Estado_Discrep;
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Numero_Oficio.Trim();
                    cmd.Parameters.Add("In_Chk_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Id_Chkbox_Estado;
                    cmd.Parameters.Add("Out_Cur_Ofi_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dis_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();


                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                NUMERO_OFICIO_COMPLETO = DataUtil.ObjectToStringTryParse(dr["ID_NUMERO_OFICO"]),
                                SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),
                                INSP_FIRMA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FIRMA_OFICIO"]),
                                USER_REGISTRA_OFICIO = DataUtil.ObjectToStringTryParse(dr["USER_REGISTRA_OFICIO"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                DES_TIPO_ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_ACTIVIDAD"]),
                                DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                DES_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]),
                                DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]),
                                DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_INSPECCION"]),
                                XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]),
                                XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"])
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Discrepancia.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                ID_DISCREPANCIA = Convert.ToInt32(dr["ID_DISCREPANCIA"]),
                                OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]),
                                NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]),
                                DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]),
                                DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]),
                                XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]),
                                XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]),
                                DESCRIPCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_COORDINACION"]),
                                DESCRIPCION_ESTADO_DISC = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]),
                                USUARIO_REG_DISCREP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REG_DISCREP"]),
                                DESCRIPCION_CRIPTICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"]),
                                ID_TIPO_INSP_AVSEC = Convert.ToInt32(dr["ID_TIPO_INSPECCION_AVSEC"]),
                                ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"])
                            }
                        );
                    }

                    

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Genm_Coordinacion_Tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD"].ToString().Trim(), VariablesWeb.AuthKey),
                                XID_INSPECTOR =  DataUtil.ObjectToStringTryParse(dr["XNOMBRECOMPLETO"]),
                                XID_INSPECTORES =  DataUtil.ObjectToStringTryParse(dr["INSPECTORES"])
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia_Inspeccion = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Genm_Discrepancia_Inspeccion.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Oficio_Inspeccion = l_Genm_Oficio_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_Genm_Coordinacion_Tecnica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia_Inspeccion = l_Genm_Discrepancia_Inspeccion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cumpl_air_ope_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_air_ope_pv_totales", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }



                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;
                    

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_insp_tipo_emp_ds(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Giro, string Id_Habilitacion )
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_insp_tipo_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_usuario.Add(
                            new T_GENM_USUARIO()
                            {
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]) 
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_usuario;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_get_tip_activi_pv_ds(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_tip_activi_pv_ds", cn))                
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_ds.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Actividad_ds;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_inspector_pv_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_inspector_pv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_usuario.Add(
                            new T_GENM_USUARIO()
                            {
                                ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_usuario;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cump_air_ope_total(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_cump_air_ope_total", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad_DS;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }


                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_CERTIFICACION> l_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Genm_Certificacion.Add(
                            new T_GENM_CERTIFICACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Certificacion = l_Genm_Certificacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_insp_dis_air_ope_ds(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string In_Numero_Oficio, string Id_Tipo_Actividad, string Id_Estado, string Id_Chkbox_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_insp_dis_air_ope_ds", cn))
                {
                    string Persona_Juridica = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : Id_Persona_Juridica;
                    string Numero_Oficio = In_Numero_Oficio.Equals(string.Empty) == true ? "0" : In_Numero_Oficio;
                    string Estado_Discrep = Id_Estado.Equals(string.Empty) == true ? "0" : Id_Estado;

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Actividad.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Estado_Discrep;
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Numero_Oficio.Trim();
                    cmd.Parameters.Add("In_Chk_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Id_Chkbox_Estado;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);
                        obj.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.DES_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                    (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        obj.XMATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REGISTRA"]);
                        obj.INSPECTOR_PROGRAMA = DataUtil.ObjectToStringTryParse(dr["INSPECTOR_PROGRAMA"]);
                        obj.XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_ACTIVIDAD"]);
                        obj.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        obj.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);                        
                        l_T_Genm_Inspeccion.Add(obj);
                    }


                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCIONES = Convert.ToInt32(dr["ID_INSPECCION"]),
                                SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),
                                INSP_FIRMA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FIRMA_OFICIO"]),
                                USER_REGISTRA_OFICIO = DataUtil.ObjectToStringTryParse(dr["USER_REGISTRA_OFICIO"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Genm_Discrepancia.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                ID_DISCREPANCIA = Convert.ToInt32(dr["ID_DISCREPANCIA"]),
                                OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]),
                                NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]),
                                DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]),
                                DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]),
                                XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]),
                                XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]),
                                DESCRIPCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_COORDINACION"]),
                                DESCRIPCION_ESTADO_DISC = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]),
                                USUARIO_REG_DISCREP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REG_DISCREP"]),
                                DESCRIPCION_CRIPTICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey),
                                DES_CT = DataUtil.ObjectToStringTryParse(dr["DES_COORDINACION"])
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia_Inspeccion = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Genm_Discrepancia_Inspeccion.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"])
                            }
                        );
                    }



                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Oficio_Inspeccion = l_Genm_Oficio_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia_Inspeccion = l_Genm_Discrepancia_Inspeccion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_get_tip_activi_discrep(string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_tip_activi_discrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_ds.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Actividad_ds;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cumpl_avsc_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_cumpl_avsc_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)                                
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])                                
                            }
                        );
                    }


                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_CIUDAD> l_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_Genm_Ciudad;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cumpl_nav_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_cumpl_nav_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro.Trim());
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)                                
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO_CIUDAD"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_Mae_Aerodromo;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cumpl_aerodro_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_cumpl_aerodro_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO_CIUDAD"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_Mae_Aerodromo;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_get_tip_activ_ct(string Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_tip_activ_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_ds.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Actividad_ds;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_planif_air_ope_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_planif_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Estado_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"]),
                                XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey)

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }


                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_CERTIFICACION> l_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Genm_Certificacion.Add(
                            new T_GENM_CERTIFICACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Certificacion = l_Genm_Certificacion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_tinsp_plan_air_ope_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Estado, string Id_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_tinsp_plan_air_ope_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Estado_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Inspeccion;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Otro_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }


                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Estado_Plan_Vigilancia.Add(
                            new T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
                            {
                                ID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"])
                            }
                        );
                    }

                    List<T_GENM_CERTIFICACION> l_Genm_Certificacion = new List<T_GENM_CERTIFICACION>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Genm_Certificacion.Add(
                            new T_GENM_CERTIFICACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"])
                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector_Base = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        l_T_Genm_Inspector_Base.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["XNOMBRECOMPLETO"]) 

                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Otro_Inspector_Base = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        l_T_Genm_Otro_Inspector_Base.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["XNOMBRECOMPLETO"])

                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Estado_Plan_Vigi_Anual = l_Estado_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Certificacion = l_Genm_Certificacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector_Base = l_T_Genm_Inspector_Base;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Otro_Inspector_Base = l_T_Genm_Otro_Inspector_Base;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_meta_tip_insp_pv(string Id_Ano, string Id_Coordinacion_Tecnica, string Id_Tipo_Actividad, int Id_Mes_Inicio, int Id_Mes_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_meta_tip_insp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Ano.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad.Trim();
                    cmd.Parameters.Add("In_Mes_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Mes_Inicio;
                    cmd.Parameters.Add("In_Mes_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Mes_Fin;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT_Giros_TI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    
                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }



                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_ANO> l_T_Mae_Ano = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Ano.Add(
                           new T_MAE_ANO()
                           {
                               ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                           }
                        );
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_T_Genm_CT = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_CT.Add(
                           new T_GENM_COORDINACION_TECNICA()
                           {
                               ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                           }
                        );
                    }

                    List<T_GEND_COORDINACIONTEC_GIRO> l_T_Genm_CT_GIRO = new List<T_GEND_COORDINACIONTEC_GIRO>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Genm_CT_GIRO.Add(
                           new T_GEND_COORDINACIONTEC_GIRO()
                           {
                               ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                               ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                           }
                        );
                    }

                    List<T_GEND_COORDITECGIRO_TIPINSPEC> l_T_Genm_CT_TIP_INSP = new List<T_GEND_COORDITECGIRO_TIPINSPEC>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_CT_TIP_INSP.Add(
                           new T_GEND_COORDITECGIRO_TIPINSPEC()
                           {
                               ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                               ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                               ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"])
                           }
                        );
                    }
                    /*
                    l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = 1,
                                DESCRIPCION = "EXPLOTADOR DE SERVICIOS AÉREOS",                                
                                ABREVIATURA = "AOC"
                            }
                        );

                    l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = 83,
                                DESCRIPCION = "RAP 129",
                                ID_GIRO = 1
                            }
                        );

                    l_T_Genm_CT_TIP_INSP.Add(
                           new T_GEND_COORDITECGIRO_TIPINSPEC()
                           {
                               ID_COORDINACION_TECNICA = 49,
                               ID_GIRO = 1,
                               DESCRIPCION = "AERONAVE EN RAMPA",
                               ID_TIPO_INSPECCION = 83
                           }
                        );
                    */
                    
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Ano = l_T_Mae_Ano;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_T_Genm_CT;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica_Giro = l_T_Genm_CT_GIRO;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_CT_Giro_Tip_Insp = l_T_Genm_CT_TIP_INSP;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_cumpl_insp_nav_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_cumpl_insp_nav_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro.Trim());
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        obj.FECHA_INICIAL = DataUtil.StrToDateDMY(dr["FECHA_INICIO"]);
                        obj.FECHA_FINAL = DataUtil.StrToDateDMY(dr["FECHA_FIN"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_AERODROMO> l_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        l_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO_CIUDAD"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_Mae_Aerodromo;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_cumpl_prog_insp_nav_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_cumpl_prog_insp_nav_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro.Trim());
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;                    
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    
                    List<T_MAE_AERODROMO> l_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Aerodromo.Add(
                            new T_MAE_AERODROMO()
                            {
                                ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO_CIUDAD"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Aerodromo = l_Mae_Aerodromo;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_pv_totales(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_pv_totales", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.XFLG_PLANIFICADO = dr["FLG_PLANIFICADO"].ToString(); ;
                        obj.XFLG_CUMPLIDO = dr["FLG_CUMPLIDO"].ToString(); ;

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }



                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;


                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_asignacion_inspector(string Id_Coordinacion_Tecnica, string Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_asignacion_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Anio.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS obj = new T_GENM_TIPO_INSPECTOR_EMP_DS();

                        obj.ID_TIPO_INSPECTOR_EMP = Convert.ToInt32(dr["ID_TIPO_INSPECTOR_EMP"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.ID_TIPO_INSPECTOR_DS = Convert.ToInt32(dr["ID_TIPO_INSPECTOR_DS"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);                        
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_TIPO_INSPECTOR = Convert.ToInt32(dr["ID_TIPO_INSPECTOR"]);
                        obj.FECHA_INICIO = DataUtil.StrToDateDMY(dr["FECHA_INICIO"]);
                        obj.FECHA_FIN = DataUtil.StrToDateDMY(dr["FECHA_FIN"]);
                        obj.XRAZONSOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);

                        l_T_Genm_Tipo_Inspector_Emp.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }


                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_Coordinacion_tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Coordinacion_tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey),
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;                    
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;                    
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_Coordinacion_tecnica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Ano = l_Anio;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_get_activ_meta_ct(string Id_Coordinacion_Tecnica, string Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_activ_meta_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Ano.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_ds = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Tipo_Actividad_ds.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Tipo_Actividad_ds;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_sel_rpt_nav_discre_ds(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Aerodromo, string In_Numero_Oficio, string Id_Estado, string Id_Chkbox_Estado, int Id_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_rpt_nav_discre_ds", cn))
                {

                    string Numero_Oficio = In_Numero_Oficio.Equals(string.Empty) == true ? "0" : In_Numero_Oficio;
                    string Estado_Discrep = Id_Estado.Equals(string.Empty) == true ? "0" : Id_Estado;

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Estado_Discrep;
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Numero_Oficio.Trim();
                    cmd.Parameters.Add("In_Chk_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Id_Chkbox_Estado;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Inspeccion;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);
                        obj.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.DES_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                    (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        obj.XMATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REGISTRA"]);
                        obj.INSPECTOR_PROGRAMA = DataUtil.ObjectToStringTryParse(dr["INSPECTOR_PROGRAMA"]);
                        obj.XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_ACTIVIDAD"]);
                        obj.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        obj.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        l_T_Genm_Inspeccion.Add(obj);
                    }


                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCIONES = Convert.ToInt32(dr["ID_INSPECCION"]),
                                SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),
                                INSP_FIRMA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FIRMA_OFICIO"]),
                                USER_REGISTRA_OFICIO = DataUtil.ObjectToStringTryParse(dr["USER_REGISTRA_OFICIO"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Genm_Discrepancia.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                ID_DISCREPANCIA = Convert.ToInt32(dr["ID_DISCREPANCIA"]),
                                OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]),
                                NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]),
                                DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]),
                                DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]),
                                XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]),
                                XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]),
                                DESCRIPCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_COORDINACION"]),
                                DESCRIPCION_ESTADO_DISC = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]),
                                USUARIO_REG_DISCREP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REG_DISCREP"]),
                                DESCRIPCION_CRIPTICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia_Inspeccion = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Genm_Discrepancia_Inspeccion.Add(
                            new T_GENM_DISCREPANCIA()
                            {                                
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"])                                
                            }
                        );
                    }



                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Oficio_Inspeccion = l_Genm_Oficio_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia_Inspeccion = l_Genm_Discrepancia_Inspeccion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cumpl_x_avsc_ds(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_cumpl_x_avsc_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }
                                        

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_CIUDAD> l_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_Genm_Ciudad;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_navega(string Id_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_per_navega", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["NRO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DateTime.MinValue.ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_pj_aero_ct(string XID_COORDINACION_TECNICA, string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_pj_aero_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                            }
                        );

                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_indice_cumplimiento(string Id_Plan_Vigilancia, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_rpt_indice_cumplimiento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Indice_General", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Indice_Detallado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<BEIndiceCumplimiento> l_T_Genm_Indice_General_Cumpl = new List<BEIndiceCumplimiento>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Indice_General_Cumpl.Add(
                            new BEIndiceCumplimiento()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DES_GIRO"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                INDICE_CUMPLE = Convert.ToDouble(dr["INDICE_CUMPLE"])
                            }
                        );
                    }

                    List<BEIndiceCumplimiento> l_T_Genm_Indice_Detallado_Cumpl = new List<BEIndiceCumplimiento>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Indice_Detallado_Cumpl.Add(
                            new BEIndiceCumplimiento()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DES_GIRO"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_INSPECCION"]),
                                NIVEL_1 = Convert.ToDouble(dr["NIVEL_1"]),
                                NIVEL_2 = Convert.ToDouble(dr["NIVEL_2"]),
                                NIVEL_3 = Convert.ToDouble(dr["NIVEL_3"]),
                                NIVEL_TOTAL = Convert.ToDouble(dr["NIVEL_TOTAL"]),
                                CANT_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["CANT_TIPO_INSPECCION"]),
                                TOTAL_SUMA = Convert.ToDouble(dr["TOTAL_SUMA"])
                            }
                        );
                    }
                    
                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }
                    
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }



                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Indice_General = l_T_Genm_Indice_General_Cumpl;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Indice_Detallado = l_T_Genm_Indice_Detallado_Cumpl;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public BEIndiceCumplimiento prd_rpt_det_indice_cumpli(BEIndiceCumplimiento o_Indice_Cumplimiento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_rpt_det_indice_cumpli", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Indice_Cumplimiento.ID_PLAN_VIGILANCIA_DS;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Indice_Cumplimiento.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Indice_Cumplimiento.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Indice_Detallado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEIndiceCumplimiento T_Indice_Cumplimiento = new BEIndiceCumplimiento();

                    

                    List<BEIndiceCumplimiento> l_Genm_Det_Indice = new List<BEIndiceCumplimiento>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Det_Indice.Add(
                            new BEIndiceCumplimiento()
                            {                                
                                DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DES_GIRO"]),                                
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),                                
                                DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_INSPECCION"]),
                                NIVEL_1 = Convert.ToDouble(dr["NIVEL_1"]),
                                NIVEL_2 = Convert.ToDouble(dr["NIVEL_2"]),
                                NIVEL_3 = Convert.ToDouble(dr["NIVEL_3"]),                                
                                CANT_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["CANT_TIPO_INSPECCION"])
                            }
                        );
                    }

                    T_Indice_Cumplimiento.l_Indice_Cumplimiento = l_Genm_Det_Indice;

                    cn.Close();

                    return T_Indice_Cumplimiento;



                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_graf_indice_cumpli(string Id_Plan_Vigilancia, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_rpt_graf_indice_cumpli", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Indice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<BEIndiceCumplimiento> l_T_Genm_Indice_General_Cumpl = new List<BEIndiceCumplimiento>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Indice_General_Cumpl.Add(
                            new BEIndiceCumplimiento()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),                                
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                INDICE_CUMPLE = Convert.ToDouble(dr["INDICE_CUMPLE"])
                            }
                        );
                    }
                    

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]),
                               COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]),
                           }
                        );
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Coordinacion_Tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Indice_General = l_T_Genm_Indice_General_Cumpl;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_Coordinacion_Tecnica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Ano = l_Anio;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<BEIndiceCumplimiento> prd_graf_indice_cumpli(string Id_Plan_Vigilancia, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_VIGILANCIA_BI.prd_graf_indice_cumpli", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Indice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEIndiceCumplimiento> l_Genm_Indice = new List<BEIndiceCumplimiento>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEIndiceCumplimiento o_BEIndiceCumplimiento = new BEIndiceCumplimiento();
                        o_BEIndiceCumplimiento.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_BEIndiceCumplimiento.DES_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]);
                        o_BEIndiceCumplimiento.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_BEIndiceCumplimiento.DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DES_GIRO"]);
                        o_BEIndiceCumplimiento.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_BEIndiceCumplimiento.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_BEIndiceCumplimiento.INDICE_CUMPLE = Convert.ToDouble(dr["INDICE_CUMPLE"]);
                        l_Genm_Indice.Add(o_BEIndiceCumplimiento);
                    }

                    cn.Close();
                    return l_Genm_Indice;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_programa_avsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_programa_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;  
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR_PROGRAMA"]);
                        obj.CANT_INSPECCION = Convert.ToInt32(dr["TIPO_INSPECIION"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    
                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    
                    List<T_GENM_CIUDAD> l_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_Genm_Ciudad.Add(
                            new T_GENM_CIUDAD()
                            {
                                ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_PAIS = DataUtil.ObjectToIntTryParse(dr["ID_PAIS"])
                            }
                        );
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;                    
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;                    
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Ciudad = l_Genm_Ciudad;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_masivo(string Id_Plan_Vigilancia, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_mes_masivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado_Planficiado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Planificado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Mes;
                }
            }
        }

        public List<T_MAE_MES> prd_get_mes_aprobado(string Id_Plan_Vigilancia, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_mes_aprobado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Mae_Mes;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_por_aprobar_pv(string Id_Plan_Vigilancia_DS, int Id_Estado_Planificado, int Id_Estado_Programado, string Id_Mes, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_por_aprobar_pv", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("In_Id_Estado_Planficiado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Planificado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;                    
                    cmd.Parameters.Add("Out_Plan_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        o_Genm_Plan_Vigilancia.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(dr["IDX"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_MES = dr["DESC_MES"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.ESTADO_INSPECCION = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.ID_FILTRO = Convert.ToInt32(dr["CONDICION"].ToString().Trim());
                        o_Genm_Plan_Vigilancia.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"].ToString().Trim());


                        l_T_Genm_Plan_Vigi_Anual.Add(o_Genm_Plan_Vigilancia);
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;

                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_insp_nav_discrep(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Tipo_Inspeccion, string Id_Estado, string Id_Chk_Estado, bool Id_Flg)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_insp_nav_discrep", cn))
                {
                                        
                    string Estado_Discrep = Id_Estado.Equals(string.Empty) == true ? "0" : Id_Estado;

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aerodromo;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Inspeccion;
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Estado_Discrep;
                    cmd.Parameters.Add("In_Chk_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Id_Chk_Estado;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.XDIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESC_CT"]);
                        obj.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(dr["DESC_PV"]);
                        obj.DES_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["DESC_RAZON"]);
                        obj.DES_AER_NAV = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        obj.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        obj.DES_OACI_NAV = DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_ACTIVIDAD"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["USUARIO"]);
                        obj.NUM_OFI_PV = DataUtil.ObjectToStringTryParse(dr["NUM_OFICIO"]);                        
                        obj.OBSERVACION = Id_Flg ? DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]) : DataUtil.ObjectToStringTryParse(dr["OBS_CORTA_DISC"]);                       
                        obj.DOC_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]);
                        obj.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                        obj.DESC_ESTADO_DIS = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"]);
                        obj.DESC_CRITICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"]);
                        l_T_Genm_Inspeccion.Add(obj);
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_por_desaprobar_pv(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_por_desaprobar_pv", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("Out_Plan_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        o_Genm_Plan_Vigilancia.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(dr["IDX"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.DESCRIPCION_MES = dr["DESC_MES"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.ESTADO_INSPECCION = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.XID_TIPO_ACTIVIDAD_DS = dr["DESC_TIPO_ACTIVIDAD"].ToString().Trim();
                        o_Genm_Plan_Vigilancia.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"].ToString().Trim());
                        o_Genm_Plan_Vigilancia.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION"].ToString().Trim());
                        o_Genm_Plan_Vigilancia.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"].ToString().Trim());
                        o_Genm_Plan_Vigilancia.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString().Trim());

                        l_T_Genm_Plan_Vigi_Anual.Add(o_Genm_Plan_Vigilancia);
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;

                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_seg_ofi_avsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_seg_ofi_avsec", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.DES_ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO"]);
                        obj.NUM_OFI_PV = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]);
                        obj.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["PLAZO_VENCIMIENTO"]);
                        obj.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["LUGAR"]);
                        obj.DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["EMPRESA"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);                        
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["COD_USER"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TPINSP"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]);
                        obj.XID_OFICIO_REITERATIVO = DataUtil.ObjectToStringTryParse(dr["OFICIO_REFERENCIA"]);
                        obj.DESC_ESTADO_DIS = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]);
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["NORMA_AFECTADA"]);
                        obj.DES_AER_NAV = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_LEVANTAMIENTO"]);
                        l_T_Genm_Inspeccion.Add(obj);
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_discrep_avsec(string Id_Plan_Vigilancia_DS, string Id_Ciudad, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_discrep_avsec", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_DISCREPANCIA> l_T_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA obj = new T_GENM_DISCREPANCIA();

                        obj.DES_CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        obj.DES_GIRO = DataUtil.ObjectToStringTryParse(dr["GIRO"]);
                        obj.DES_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        obj.CANT_INSPECCIONES = DataUtil.ObjectToIntTryParse(dr["CANT_INSPECCIONES"]);
                        obj.PESO_TOTAL = DataUtil.ObjectToIntTryParse(dr["PESO"]);
                        obj.DES_RATIO = DataUtil.ObjectToStringTryParse(dr["RATIO"]);
                        l_T_Genm_Discrepancia.Add(obj);
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_T_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_insp_pv_totales(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_insp_pv_totales", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_InspectoresResp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_GiroHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.XFLG_PLANIFICADO = dr["FLG_PLANIFICADO"].ToString(); ;
                        obj.XFLG_CUMPLIDO = dr["FLG_CUMPLIDO"].ToString();
                        obj.ID_INSPECTOR_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECTOR"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }

                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]),
                                ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]),
                                ID_INSPECTOR_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + ", " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])

                            }
                        );
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Tipo_Inspector_Emp.Add(
                            new T_GENM_TIPO_INSPECTOR_EMP_DS()
                            {
                                ID_TIPO_INSPECTOR_EMP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_EMP"]),
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                ID_TIPO_INSPECTOR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR_DS"]),
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]),
                                FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION_CORTA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CORTA"]),
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey),
                                ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]),
                                XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }




                    List<T_GENM_HABILITACION> l_HabilitacionGiro = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_HabilitacionGiro.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                           new T_GENM_PERSONA_JURIDICA()
                           {
                               ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                               RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                               RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                           }
                        );
                    }



                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_MAE_TIPO_ACTIVIDAD_DS> l_Mae_Tipo_Actividad = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        l_Mae_Tipo_Actividad.Add(
                            new T_MAE_TIPO_ACTIVIDAD_DS()
                            {
                                ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspector = l_T_Genm_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_HabilitacionGiro = l_HabilitacionGiro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Actividad_DS = l_Mae_Tipo_Actividad;


                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_discrepancia(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Estado_Discrepancia, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_discrepancia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Estado_Discrepancia;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);
                        obj.XDIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["COORDINACION_TECNICA"]);
                        obj.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        obj.DES_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_ACTIVIDAD"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.DES_LUGAR_TRAMO = DataUtil.ObjectToStringTryParse(dr["ESTADO_ISNPECCION"]);
                        obj.NUM_OFI_PV = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]);
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]);
                        obj.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                        obj.DESC_ESTADO_DIS = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_DISCREPANCIA"]);
                        obj.DOC_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"]);
                        
                        l_T_Genm_Inspeccion.Add(obj);
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }
        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_cumplidas_avsec(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_rpt_cumplidas_avsec", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("In_Id_Estado_Aprobado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Aprobado;
                    cmd.Parameters.Add("In_Id_Estado_Programado", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Programado;                    
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;                    
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Plan_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        o_Genm_Plan_Vigilancia.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Genm_Plan_Vigilancia.ID_ACTIVIDAD_PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["ID_ACTIVIDAD_DS"]);
                        o_Genm_Plan_Vigilancia.ID_INSPECCION_CUMPLIDO = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION"]);
                        o_Genm_Plan_Vigilancia.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Genm_Plan_Vigilancia.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Genm_Plan_Vigilancia.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_ACTIVIDAD"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_Genm_Plan_Vigilancia.XID_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR_ASIGNADO"]);
                        o_Genm_Plan_Vigilancia.XFLG_CUMPLIDO = DataUtil.ObjectToStringTryParse(dr["CUMPLIDO"]);
                        o_Genm_Plan_Vigilancia.LOGIN = DataUtil.ObjectToStringTryParse(dr["INSPECTOR_REGISTRO"]);
                        o_Genm_Plan_Vigilancia.DESC_FECHA_OFICIO = dr["OFICIO"].ToString().Trim();

                        l_T_Genm_Plan_Vigi_Anual.Add(o_Genm_Plan_Vigilancia);
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;

                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_insp_planificadas(string Id_Coordinacion_Tecnica, string Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_rpt_insp_planificadas", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Anio.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Insp_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        o_Genm_Plan_Vigilancia.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Genm_Plan_Vigilancia.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_Genm_Plan_Vigilancia.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Genm_Plan_Vigilancia.DESCRIPCION_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_Genm_Plan_Vigilancia.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        l_T_Genm_Plan_Vigi_Anual.Add(o_Genm_Plan_Vigilancia);
                    }

                    List<T_MAE_TIPO_INSPECTOR> l_T_Mae_Tipo_Inspector = new List<T_MAE_TIPO_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_INSPECTOR obj = new T_MAE_TIPO_INSPECTOR();

                        obj.ID_TIPO_INSPECTOR = Convert.ToInt32(dr["ID_TIPO_INSPECTOR"]);
                        obj.DESC_TIPO_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECTOR"]);
                        obj.DESC_CORTA = DataUtil.ObjectToStringTryParse(dr["DESC_CORTA"]);
                        l_T_Mae_Tipo_Inspector.Add(obj);
                    }

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS obj = new T_GENM_TIPO_INSPECTOR_EMP_DS();

                        obj.ID_TIPO_INSPECTOR_EMP = Convert.ToInt32(dr["ID_TIPO_INSPECTOR_EMP"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.ID_TIPO_INSPECTOR_DS = Convert.ToInt32(dr["ID_TIPO_INSPECTOR_DS"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_TIPO_INSPECTOR = Convert.ToInt32(dr["ID_TIPO_INSPECTOR"]);
                        obj.FECHA_INICIO = DataUtil.StrToDateDMY(dr["FECHA_INICIO"]);
                        obj.FECHA_FIN = DataUtil.StrToDateDMY(dr["FECHA_FIN"]);
                        obj.XNOMBREINSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);

                        l_T_Genm_Tipo_Inspector_Emp.Add(obj);
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_Coordinacion_tecnica = new List<T_GENM_COORDINACION_TECNICA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Coordinacion_tecnica.Add(
                            new T_GENM_COORDINACION_TECNICA()
                            {
                                ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey),
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Insp_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        o_Genm_Plan_Vigilancia.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Genm_Plan_Vigilancia.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Genm_Plan_Vigilancia.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Genm_Plan_Vigilancia.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Genm_Plan_Vigilancia.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Genm_Plan_Vigilancia.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Genm_Plan_Vigilancia.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Genm_Plan_Vigilancia.ID_TIPO_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECTOR"]);
                        l_T_Genm_Plan_Insp_Anual.Add(o_Genm_Plan_Vigilancia);
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspector = l_T_Mae_Tipo_Inspector;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Tipo_Inspector_Emp = l_T_Genm_Tipo_Inspector_Emp;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_Coordinacion_tecnica;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Ano = l_Anio;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Gir_Hab_PerJur = l_T_Genm_Plan_Insp_Anual;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_air_ope_pv(string Id_CT, string Id_Pla_Vigilancia_DS, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GRAFICOS_DGAC.prd_air_ope_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Total_Insp_Con_Dis", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Insp_Sin_Dis", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Cumplido", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Por_Cumplir", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_No_Programada", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Planificado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Por_Cumplir", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Cumplida", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Con_Dis", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Sin_Dis", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Max_Valor", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CT_Descripcion", OracleDbType.Varchar2, 150).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_CT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Pla_Vigilancia_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cumplido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Por_Cumplir", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_No_Programadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<BEGrafico> l_BEGrafico = new List<BEGrafico>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEGrafico o_Grafico = new BEGrafico();
                        o_Grafico.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_Grafico.PLANIFICADA = DataUtil.ObjectToIntTryParse(dr["Planificadas"]);
                        o_Grafico.CUMPLIDO = DataUtil.ObjectToIntTryParse(dr["Insp_Cumplidas"]);
                        o_Grafico.POR_CUMPLIR = DataUtil.ObjectToIntTryParse(dr["Insp_Por_Cumplir"]);
                        o_Grafico.PORCENTAJE_CUMPLIDO = DataUtil.ObjectToStringTryParse(dr["Porcentaje_Cumplida"]);
                        o_Grafico.PORCENTAJE_POR_CUMPLIR = DataUtil.ObjectToStringTryParse(dr["Porcentaje_Por_Cumplir"]);
                        o_Grafico.NO_PROGRAMADO = DataUtil.ObjectToIntTryParse(dr["Insp_No_Programadas"]);
                        o_Grafico.PLANIFI_NO_PROGRAMADO = DataUtil.ObjectToIntTryParse(dr["Insp_Plan_No_prog"]);
                        l_BEGrafico.Add(o_Grafico);
                    }

                    string Total_Mes = "";
                    
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        Total_Mes = Total_Mes + '"' +  DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + '"' + ",";
                    }

                    string Total_Cumplido = "";
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        Total_Cumplido = Total_Cumplido + DataUtil.ObjectToStringTryParse(dr["TOTAL_CUMPLIDO"]) + ",";
                    }

                    string Total_Por_Cumplir = "";
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        Total_Por_Cumplir = Total_Por_Cumplir + DataUtil.ObjectToStringTryParse(dr["TOTAL_POR_CUMPLIR"]) + ",";
                    }

                    string Total_No_Programado = "";
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        Total_No_Programado = Total_No_Programado + DataUtil.ObjectToStringTryParse(dr["Total_No_Programada"]) + ",";
                    }


                    o_T_Genm_Plan_Vigilancia_DS.l_BEGrafico = l_BEGrafico;

                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_INSP_CON_DIS = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_INSP_SIN_DIS = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString());

                    o_T_Genm_Plan_Vigilancia_DS.CUMPLIDO_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.POR_CUMPLIR_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[3].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.NO_PROGRAMADAS_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[4].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.CUMPLIDO_NO_PROGRAMADAS_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString()) + DataUtil.ObjectToIntTryParse(cmd.Parameters[4].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PLANIFICADO_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[5].Value.ToString());                    
                    o_T_Genm_Plan_Vigilancia_DS.PORC_PLANIFICADA_POR_CUMPLIR = DataUtil.ObjectToStringTryParse(cmd.Parameters[6].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_PLANIFICADA_CUMPLIDO = DataUtil.ObjectToStringTryParse(cmd.Parameters[7].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_INSP_CON_DIS = DataUtil.ObjectToStringTryParse(cmd.Parameters[8].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_INSP_SIN_DIS = DataUtil.ObjectToStringTryParse(cmd.Parameters[9].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.MAX_VALOR = DataUtil.ObjectToIntTryParse(cmd.Parameters[10].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.DES_CT = DataUtil.ObjectToStringTryParse(cmd.Parameters[11].Value.ToString());

                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_MES = Total_Mes.TrimEnd(',');
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_CUMPLIDO = Total_Cumplido.TrimEnd(',');
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_POR_CUMPLIR = Total_Por_Cumplir.TrimEnd(',');
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_NO_PROGRAMADA = Total_No_Programado.TrimEnd(',');

                    cn.Close();
                    return o_T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_nav_avsec_pv(string Id_CT, string Id_Pla_Vigilancia_DS, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GRAFICOS_DGAC.prd_nav_avsec_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Total_Insp_Con_Dis", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Insp_Sin_Dis", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Cumplido", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Por_Cumplir", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_No_Programada", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Total_Planificado", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Por_Cumplir", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Cumplida", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Con_Dis", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Porcentaje_Sin_Dis", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Max_Valor", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CT_Descripcion", OracleDbType.Varchar2, 150).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_CT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Pla_Vigilancia_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cumplido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Por_Cumplir", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_No_Programadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<BEGrafico> l_BEGrafico = new List<BEGrafico>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEGrafico o_Grafico = new BEGrafico();
                        o_Grafico.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        o_Grafico.PLANIFICADA = DataUtil.ObjectToIntTryParse(dr["Planificadas"]);
                        o_Grafico.CUMPLIDO = DataUtil.ObjectToIntTryParse(dr["Insp_Cumplidas"]);
                        o_Grafico.POR_CUMPLIR = DataUtil.ObjectToIntTryParse(dr["Insp_Por_Cumplir"]);
                        o_Grafico.PORCENTAJE_CUMPLIDO = DataUtil.ObjectToStringTryParse(dr["Porcentaje_Cumplida"]);
                        o_Grafico.PORCENTAJE_POR_CUMPLIR = DataUtil.ObjectToStringTryParse(dr["Porcentaje_Por_Cumplir"]);
                        o_Grafico.NO_PROGRAMADO = DataUtil.ObjectToIntTryParse(dr["Insp_No_Programadas"]);
                        o_Grafico.PLANIFI_NO_PROGRAMADO = DataUtil.ObjectToIntTryParse(dr["Insp_Plan_No_prog"]);
                        l_BEGrafico.Add(o_Grafico);
                    }

                    string Total_Mes = "";

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        Total_Mes = Total_Mes + '"' + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]) + '"' + ",";
                    }

                    string Total_Cumplido = "";
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        Total_Cumplido = Total_Cumplido + DataUtil.ObjectToStringTryParse(dr["TOTAL_CUMPLIDO"]) + ",";
                    }

                    string Total_Por_Cumplir = "";
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        Total_Por_Cumplir = Total_Por_Cumplir + DataUtil.ObjectToStringTryParse(dr["TOTAL_POR_CUMPLIR"]) + ",";
                    }

                    string Total_No_Programado = "";
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        Total_No_Programado = Total_No_Programado + DataUtil.ObjectToStringTryParse(dr["Total_No_Programada"]) + ",";
                    }


                    o_T_Genm_Plan_Vigilancia_DS.l_BEGrafico = l_BEGrafico;

                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_INSP_CON_DIS = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_INSP_SIN_DIS = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString());

                    o_T_Genm_Plan_Vigilancia_DS.CUMPLIDO_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.POR_CUMPLIR_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[3].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.NO_PROGRAMADAS_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[4].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.CUMPLIDO_NO_PROGRAMADAS_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString()) + DataUtil.ObjectToIntTryParse(cmd.Parameters[4].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PLANIFICADO_TOTAL = DataUtil.ObjectToIntTryParse(cmd.Parameters[5].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_PLANIFICADA_POR_CUMPLIR = DataUtil.ObjectToStringTryParse(cmd.Parameters[6].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_PLANIFICADA_CUMPLIDO = DataUtil.ObjectToStringTryParse(cmd.Parameters[7].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_INSP_CON_DIS = DataUtil.ObjectToStringTryParse(cmd.Parameters[8].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.PORC_INSP_SIN_DIS = DataUtil.ObjectToStringTryParse(cmd.Parameters[9].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.MAX_VALOR = DataUtil.ObjectToIntTryParse(cmd.Parameters[10].Value.ToString());
                    o_T_Genm_Plan_Vigilancia_DS.DES_CT = DataUtil.ObjectToStringTryParse(cmd.Parameters[11].Value.ToString());

                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_MES = Total_Mes.TrimEnd(',');
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_CUMPLIDO = Total_Cumplido.TrimEnd(',');
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_POR_CUMPLIR = Total_Por_Cumplir.TrimEnd(',');
                    o_T_Genm_Plan_Vigilancia_DS.TOTAL_NO_PROGRAMADA = Total_No_Programado.TrimEnd(',');

                    cn.Close();
                    return o_T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_emp_air_ope_ds(int Id_Plan_Vigilancia_DS, int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_rpt_emp_air_ope_ds", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Plan_Vigilancia_DS;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);
                        obj.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.DES_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                    (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        obj.XMATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REGISTRA"]);
                        obj.INSPECTOR_PROGRAMA = DataUtil.ObjectToStringTryParse(dr["INSPECTOR_PROGRAMA"]);
                        obj.XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_ACTIVIDAD"]);
                        obj.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        obj.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        l_T_Genm_Inspeccion.Add(obj);
                    }


                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCIONES = Convert.ToInt32(dr["ID_INSPECCION"]),
                                SIGLAS_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),
                                INSP_FIRMA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FIRMA_OFICIO"]),
                                USER_REGISTRA_OFICIO = DataUtil.ObjectToStringTryParse(dr["USER_REGISTRA_OFICIO"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey) + "," + CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Genm_Discrepancia.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_OFICIO_INSPECCION = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"]),
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]),
                                ID_DISCREPANCIA = Convert.ToInt32(dr["ID_DISCREPANCIA"]),
                                OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]),
                                NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]),
                                DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]),
                                DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]),
                                XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]),
                                XFECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["XFECHA_REGISTRO"]),
                                DESCRIPCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_COORDINACION"]),
                                DESCRIPCION_ESTADO_DISC = DataUtil.ObjectToStringTryParse(dr["ESTADO_DISCREPANCIA"]),
                                USUARIO_REG_DISCREP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REG_DISCREP"]),
                                DESCRIPCION_CRIPTICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"])
                            }
                        );
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey),
                                DES_CT = DataUtil.ObjectToStringTryParse(dr["DES_COORDINACION"])
                            }
                        );
                    }

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia_Inspeccion = new List<T_GENM_DISCREPANCIA>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_Genm_Discrepancia_Inspeccion.Add(
                            new T_GENM_DISCREPANCIA()
                            {
                                ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"])
                            }
                        );
                    }



                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Oficio_Inspeccion = l_Genm_Oficio_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia = l_Genm_Discrepancia;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Discrepancia_Inspeccion = l_Genm_Discrepancia_Inspeccion;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_discrepancia_nav(T_GENM_PLAN_VIGILANCIA_DS o_Datos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_rpt_discrepancia_nav", cn))
                {
                                        
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Datos.XID_ESTADO_PLANVIGILANCIA_DS;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_INSPECCION> l_T_Genm_Inspeccion = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ITEM = Convert.ToInt32(dr["ROWN"]);
                        obj.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"]);                        
                        obj.DES_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        obj.DES_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        obj.XGIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        obj.XHABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        obj.DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        obj.XTIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_ACTIVIDAD"]);
                        obj.DES_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        obj.DES_AER_NAV = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        obj.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        obj.DES_OACI_NAV = DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        obj.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        obj.DESC_SATISFACTORIA = DataUtil.ObjectToStringTryParse(dr["ESTADO_ISNPECCION"]);
                        obj.USUARIO_REGISTRA_INSP = DataUtil.ObjectToStringTryParse(dr["USUARIO_REGISTRO"]);
                        obj.DES_LUGAR_TRAMO = DataUtil.ObjectToStringTryParse(dr["ESTADO_ISNPECCION"]);
                        obj.NUM_OFI_PV = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]);
                        obj.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]);
                        obj.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                        obj.DESC_ESTADO_DIS = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_DISCREPANCIA"]);
                        obj.DESC_CRITICIDAD = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CRIPTICIDAD"]);
                        obj.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD_DESC"]);

                        l_T_Genm_Inspeccion.Add(obj);
                    }

                    List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Plan_Vigilancia.Add(
                            new T_GENM_PLAN_VIGILANCIA_DS()
                            {
                                ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_VIGILANCIA_DS"]),
                                DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DES_ESTADO"]),
                                DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                XID_DIRECCION_COORDINACION = DataUtil.ObjectToStringTryParse(dr["DES_COORD_TECNICA"]),
                                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey)
                            }
                        );
                    }


                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_Plan_Vigilancia = l_Plan_Vigilancia;


                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGILANCIA_DS prd_rpt_meta_dia_util(string Id_Ano, string Id_Coordinacion_Tecnica, string Id_Tipo_Actividad, int Id_Mes_Inicio, int Id_Mes_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_meta_dia_util", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Ano.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad.Trim();
                    cmd.Parameters.Add("In_Mes_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Mes_Inicio;
                    cmd.Parameters.Add("In_Mes_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Mes_Fin;
                    cmd.Parameters.Add("Out_Cur_PlanVigilancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TiposInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_CT_Giros_TI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cierre", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        obj.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        obj.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        obj.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        obj.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj.FLG_NACIONAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"]));
                        obj.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        obj.ID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]);
                        obj.FLG_PLANIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"]));
                        obj.FLG_CUMPLIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"]));
                        obj.ID_COORDITECGIRO_TIPINSPEC = Convert.ToInt32(dr["ID_COORDITECGIRO_TIPINSPEC"]);
                        obj.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        obj.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        obj.ID_LUGAR = Convert.ToInt32(dr["ID_LUGAR"]);
                        obj.ID_DISTRITO = dr["ID_DISTRITO"].ToString().Trim();
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        obj.FLG_REPROGRAMADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REPROGRAMADO"]));
                        obj.OBSERVACION_REPROGRAMADO = dr["OBSERVACION_REPROGRAMADO"].ToString();
                        obj.ID_PLAN_VIGI_ANUAL_DS_REP = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS_REP"]);
                        obj.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(dr["ID_ACTIVIDAD_PLANIFICADO"]);
                        obj.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(dr["ID_INSPECCION_CUMPLIDO"]);
                        obj.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        obj.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        obj.ID_INSPECTOR = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj.ID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"]);

                        l_T_Genm_Plan_Vigi_Anual.Add(obj);
                    }


                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Inspeccion.Add(
                            new T_MAE_TIPO_INSPECCION()
                            {
                                ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"])
                            }
                        );
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey),
                                ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"])
                            }
                        );
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"])
                            }
                        );
                    }



                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_ANO> l_T_Mae_Ano = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Ano.Add(
                           new T_MAE_ANO()
                           {
                               ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                           }
                        );
                    }

                    List<T_GENM_COORDINACION_TECNICA> l_T_Genm_CT = new List<T_GENM_COORDINACION_TECNICA>();

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_T_Genm_CT.Add(
                           new T_GENM_COORDINACION_TECNICA()
                           {
                               ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                           }
                        );
                    }

                    List<T_GEND_COORDINACIONTEC_GIRO> l_T_Genm_CT_GIRO = new List<T_GEND_COORDINACIONTEC_GIRO>();

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_T_Genm_CT_GIRO.Add(
                           new T_GEND_COORDINACIONTEC_GIRO()
                           {
                               ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                               ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                           }
                        );
                    }

                    List<T_GEND_COORDITECGIRO_TIPINSPEC> l_T_Genm_CT_TIP_INSP = new List<T_GEND_COORDITECGIRO_TIPINSPEC>();

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        l_T_Genm_CT_TIP_INSP.Add(
                           new T_GEND_COORDITECGIRO_TIPINSPEC()
                           {
                               ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]),
                               ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                               DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]),
                               ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"])
                           }
                        );
                    }

                    List<T_GENM_INSPECCION> l_T_Genm_Inspecciones = new List<T_GENM_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_INSPECCION obj = new T_GENM_INSPECCION();

                        obj.ID_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION"]);
                        obj.ID_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_ACTIVIDAD_DS"]);
                        obj.FEC_REG = DataUtil.ObjectToDateTimeTryParse(dr["FEC_REG"]);
                        obj.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        obj.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        l_T_Genm_Inspecciones.Add(obj);
                    }

                    List<T_MAE_CIERRE_PV> l_T_Mae_Cierre = new List<T_MAE_CIERRE_PV>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_CIERRE_PV obj = new T_MAE_CIERRE_PV();

                        obj.ID_CIERRE_PV = DataUtil.ObjectToIntTryParse(dr["ID_CIERRE_PV"]);
                        obj.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        obj.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        obj.ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO"]);
                        obj.FECHA_CIERRE = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_CIERRE"]);
                        l_T_Mae_Cierre.Add(obj);
                    }

                    /*
                    l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = 1,
                                DESCRIPCION = "EXPLOTADOR DE SERVICIOS AÉREOS",                                
                                ABREVIATURA = "AOC"
                            }
                        );

                    l_T_Genm_Habilitacion.Add(
                            new T_GENM_HABILITACION()
                            {
                                ID_HABILITACION = 83,
                                DESCRIPCION = "RAP 129",
                                ID_GIRO = 1
                            }
                        );

                    l_T_Genm_CT_TIP_INSP.Add(
                           new T_GEND_COORDITECGIRO_TIPINSPEC()
                           {
                               ID_COORDINACION_TECNICA = 49,
                               ID_GIRO = 1,
                               DESCRIPCION = "AERONAVE EN RAMPA",
                               ID_TIPO_INSPECCION = 83
                           }
                        );
                    */

                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Plan_Vigi_Anual = l_T_Genm_Plan_Vigi_Anual;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Giro = l_T_Genm_Giro;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Habilitacion = l_T_Genm_Habilitacion;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Ano = l_T_Mae_Ano;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica = l_T_Genm_CT;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Coordinacion_Tecnica_Giro = l_T_Genm_CT_GIRO;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_CT_Giro_Tip_Insp = l_T_Genm_CT_TIP_INSP;
                    T_Genm_Plan_Vigilancia_DS.l_T_Genm_Inspeccion = l_T_Genm_Inspecciones;
                    T_Genm_Plan_Vigilancia_DS.l_T_Mae_Cierre = l_T_Mae_Cierre;

                    cn.Close();
                    return T_Genm_Plan_Vigilancia_DS;
                }
            }
        }

        public T_MAE_ANO prd_get_cierre_pv(int In_Ano, int In_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_cierre_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Cierre", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = In_Ano;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = In_Mes;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ANO o_Ano = new T_MAE_ANO();
                    o_Ano.FLG_CIERRE = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    if (o_Ano.FLG_CIERRE)
                    {
                        
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            o_Ano.o_T_MAE_CIERRE_PV = new T_MAE_CIERRE_PV();
                            o_Ano.o_T_MAE_CIERRE_PV.ID_CIERRE_PV = DataUtil.ObjectToIntTryParse(dr["ID_CIERRE_PV"]);
                            o_Ano.o_T_MAE_CIERRE_PV.ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO"]);
                            o_Ano.o_T_MAE_CIERRE_PV.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                            o_Ano.o_T_MAE_CIERRE_PV.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                            o_Ano.o_T_MAE_CIERRE_PV.FECHA_CIERRE = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_CIERRE"]);
                        }
                    }

                    

                    cn.Close();
                    return o_Ano;
                }
            }
        }


    }
}
