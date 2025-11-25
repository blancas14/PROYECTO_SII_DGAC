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
    public class T_GENM_CERTIF_REUNIONES_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_Reunion(T_GENM_CERTIF_REUNIONES objActividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_Reunion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objActividad.XID_PROCESO_CERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Num_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.NUM_EXPEDIENTE.Trim();
                    cmd.Parameters.Add("In_Id_ano_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objActividad.XID_ANO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Doc_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.DOC_STD.Trim();
                    cmd.Parameters.Add("In_Doc_Origen_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.DOC_NUM_ORIGEN_STD.Trim();
                    cmd.Parameters.Add("In_Doc_Solicitante_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.DOC_SOLICITANTE_STD.Trim();
                    cmd.Parameters.Add("In_Fec_Ingreso", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(objActividad.FEC_INGRESO);
                    cmd.Parameters.Add("In_Asunto_Doc_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.ASUNTO_DOC_STD.Trim();
                    cmd.Parameters.Add("In_Obs_Reunion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objActividad.OBS_REUNION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objActividad.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objActividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objActividad.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objActividad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objActividad.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_CERTIF_REUNIONES> prd_sel_pag_actividades (string xId_Proceso="", int page=0, int pageSize=0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Lista_Reunion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xId_Proceso.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contactos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIF_REUNIONES> l_GENM_CERTIF_REUNIONES = new List<T_GENM_CERTIF_REUNIONES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIF_REUNIONES o_T_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
                        o_T_GENM_CERTIF_REUNIONES.RNUM = dr["RNUM"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = CShrapEncryption.EncryptString(dr["ID_CERTIF_REUNIONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CERTIF_REUNIONES.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CERTIF_REUNIONES.DOC_NUM_ORIGEN_STD = dr["DOC_NUM_ORIGEN_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.DOC_STD = dr["DOC_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.FEC_INGRESO = dr["FEC_INGRESO_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.ASUNTO_DOC_STD = dr["ASUNTO_DOC_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.XFECHA_DESIGNACION = dr["FEC_DESIGNACION"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.FLG_RECEPCIONADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RECEPCIONADO"].ToString().Trim()));
                        o_T_GENM_CERTIF_REUNIONES.FLG_DESIGNADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DESIGNADO"].ToString().Trim()));
                        o_T_GENM_CERTIF_REUNIONES.LOGIN = dr["LOGIN"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.DESC_ESTADO = dr["DESC_ESTADO"].ToString().Trim();


                        o_T_GENM_CERTIF_REUNIONES.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_CERTIF_REUNIONES.Add(o_T_GENM_CERTIF_REUNIONES);
                    }

                    cn.Close();
                    return l_GENM_CERTIF_REUNIONES;
                }
            }
        }

        public T_GENM_CERTIF_REUNIONES prd_Selec_Reunion(string xid_reunion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Selec_Reunion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certif_Reunion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_reunion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Reunion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CERTIF_REUNIONES o_GENM_CERTIF_REUNIONES = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
                        o_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = CShrapEncryption.EncryptString(dr["ID_CERTIF_REUNIONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CERTIF_REUNIONES.NUM_EXPEDIENTE = dr["NUM_EXPEDIENTE"].ToString().Trim();
                        o_GENM_CERTIF_REUNIONES.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CERTIF_REUNIONES.DOC_STD = dr["DOC_STD"].ToString().Trim();
                        o_GENM_CERTIF_REUNIONES.FEC_INGRESO = dr["FEC_INGRESO_STD"].ToString().Trim();
                        o_GENM_CERTIF_REUNIONES.ASUNTO_DOC_STD = dr["ASUNTO_DOC_STD"].ToString().Trim();
                        o_GENM_CERTIF_REUNIONES.OBS_REUNION = dr["OBS_REUNION"].ToString().Trim().ToUpper();
                        o_GENM_CERTIF_REUNIONES.DOC_NUM_ORIGEN_STD = dr["DOC_NUM_ORIGEN_STD"].ToString().Trim();
                        o_GENM_CERTIF_REUNIONES.DOC_SOLICITANTE_STD = dr["DOC_DOLICITANTE_STD"].ToString().Trim();
                        o_GENM_CERTIF_REUNIONES.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_CERTIF_REUNIONES.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CERTIF_REUNIONES.FLG_DESIGNADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DESIGNADO"].ToString().Trim()));



                    }

                    cn.Close();
                    return o_GENM_CERTIF_REUNIONES;

                }
            }
        }


        public Dictionary<string, object> prd_update_Reunion(T_GENM_CERTIF_REUNIONES objActividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_update_Reunion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objActividad.XID_PROCESO_CERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Reunion_Certif", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objActividad.XID_CERTIF_REUNINES.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Num_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.NUM_EXPEDIENTE.Trim();
                    cmd.Parameters.Add("In_Id_ano_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objActividad.XID_ANO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Doc_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.DOC_STD.Trim();
                    cmd.Parameters.Add("In_Doc_Origen_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.DOC_NUM_ORIGEN_STD.Trim();
                    cmd.Parameters.Add("In_Doc_Solicitante_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.DOC_SOLICITANTE_STD.Trim();
                    cmd.Parameters.Add("In_Fec_Ingreso", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(objActividad.FEC_INGRESO);
                    cmd.Parameters.Add("In_Asunto_Doc_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = objActividad.ASUNTO_DOC_STD.Trim();
                    cmd.Parameters.Add("In_Obs_Reunion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objActividad.OBS_REUNION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objActividad.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objActividad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objActividad.FEC_ACT;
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

        public List<T_GENM_CERTIF_REUNIONES> prd_sel_pag_Hactividades(string xid_certificacion = "", string xid_Fase = "", int page = 0, int pageSize = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Lista_HReunion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_certificacion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Fase", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_Fase.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Reuniones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIF_REUNIONES> l_GENM_CERTIF_REUNIONES = new List<T_GENM_CERTIF_REUNIONES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIF_REUNIONES o_T_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
                        o_T_GENM_CERTIF_REUNIONES.RNUM = dr["RNUM"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = CShrapEncryption.EncryptString(dr["ID_CERTIF_REUNIONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CERTIF_REUNIONES.XID_PROCESO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_PROCESO_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_CERTIF_REUNIONES.DOC_NUM_ORIGEN_STD = dr["DOC_NUM_ORIGEN_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.DOC_STD = dr["DOC_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.FEC_INGRESO = dr["FEC_INGRESO_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.ASUNTO_DOC_STD = dr["ASUNTO_DOC_STD"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.XFECHA_DESIGNACION = dr["FEC_DESIGNACION"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.FLG_RECEPCIONADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RECEPCIONADO"].ToString().Trim()));
                        o_T_GENM_CERTIF_REUNIONES.FLG_DESIGNADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DESIGNADO"].ToString().Trim()));
                        o_T_GENM_CERTIF_REUNIONES.LOGIN = dr["LOGIN"].ToString().Trim();
                        o_T_GENM_CERTIF_REUNIONES.DESC_ESTADO = dr["DESC_ESTADO"].ToString().Trim();


                        o_T_GENM_CERTIF_REUNIONES.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_CERTIF_REUNIONES.Add(o_T_GENM_CERTIF_REUNIONES);
                    }

                    cn.Close();
                    return l_GENM_CERTIF_REUNIONES;
                }
            }
        }


    }
}
