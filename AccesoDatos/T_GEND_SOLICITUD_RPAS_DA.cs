using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_SOLICITUD_RPAS_DA : BaseConexion
    {
        public List<T_GEND_SOLICITUD_RPAS> PRD_PAGINA_SOLICITUD_RPAS(T_GEND_SOLICITUD_RPAS solicitud, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_PAGINA_SOLICITUD_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(solicitud.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Num_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(solicitud.NUMERO_DOC);
                    cmd.Parameters.Add("In_Nombre_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(solicitud.NOM_SOLICITANTE);
                    cmd.Parameters.Add("In_Tipo_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(solicitud.STR_TIPO_ACTIVIDAD).Length == 0 ? "0" : DataUtil.NullString(solicitud.STR_TIPO_ACTIVIDAD);
                    cmd.Parameters.Add("In_Str_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(solicitud.STR_EXPEDIENTE);
                    cmd.Parameters.Add("Out_Cur_Solicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_SOLICITUD_RPAS> l_GEND_SOLICITUD_RPAS = new List<T_GEND_SOLICITUD_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_SOLICITUD_RPAS o_T_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
                        o_T_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString(), VariablesWeb.AuthKey);
                        o_T_GEND_SOLICITUD_RPAS.CONT_SOLICITUD = DataUtil.ObjectToInt32(dr["CONT_SOLICITUD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD"].ToString(), VariablesWeb.AuthKey);
                        o_T_GEND_SOLICITUD_RPAS.ID_SOLICITUD_RPAS = DataUtil.ObjectToInt32(dr["ID_SOLICITUD_RPAS"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.STR_EXPEDIENTE = DataUtil.NullString(dr["STR_EXPEDIENTE"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.STR_FEC_SOLICITUD = DataUtil.NullString(dr["FEC_SOLICITUD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt32(dr["ID_TIPO_DOCUMENTO"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_TIPO_DOCUMENTO = DataUtil.NullString(dr["DESC_TIPO_DOC"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.NUMERO_DOC = DataUtil.NullString(dr["NUMERO_DOC"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.NOM_SOLICITANTE = DataUtil.NullString(dr["NOM_SOLICITANTE"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.ID_TIPO_ACTIVIDAD = DataUtil.ObjectToInt32(dr["ID_TIPO_ACTIVIDAD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_TIPO_ACTIVIDAD = DataUtil.NullString(dr["DESC_TIPO_ACTIVIDAD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.ID_ESTADO_SOLICITUD_RPAS = DataUtil.ObjectToInt32(dr["ID_ESTADO_SOLICITUD_RPAS"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_ESTADO = DataUtil.NullString(dr["DESC_ESTADO"].ToString());

                        o_T_GEND_SOLICITUD_RPAS.TotalVirtual = Convert.ToInt32(cmd.Parameters["Out_Var_Total"].Value.ToString().Trim());
                        l_GEND_SOLICITUD_RPAS.Add(o_T_GEND_SOLICITUD_RPAS);
                    }

                    cn.Close();
                    return l_GEND_SOLICITUD_RPAS;
                }
            }
        }

        public List<T_GEND_SOLICITUD_RPAS> PRD_SELECT_SOLICITUD_POR_MES(string XID_ANO, string XID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_SOLICITUD_POR_MES", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_ANO.Trim());
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_MES.Trim());
                    cmd.Parameters.Add("Out_Cur_Solicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_SOLICITUD_RPAS> L_GEND_SOLICITUD_RPAS = new List<T_GEND_SOLICITUD_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
                        o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.FEC_SOLICITUD = Convert.ToDateTime(dr["FEC_SOLICITUD"]);
                        o_GEND_SOLICITUD_RPAS.STR_FEC_SOLICITUD = DataUtil.NullString(dr["STR_FEC_SOLICITUD"]);
                        o_GEND_SOLICITUD_RPAS.STR_EXPEDIENTE = DataUtil.NullString(dr["STR_EXPEDIENTE"]);
                        o_GEND_SOLICITUD_RPAS.NOM_SOLICITANTE = DataUtil.NullString(dr["NOM_SOLICITANTE"]);
                        o_GEND_SOLICITUD_RPAS.DESC_TIPO_ACTIVIDAD = DataUtil.NullString(dr["DESC_TIPO_ACTIVIDAD"]);
                        o_GEND_SOLICITUD_RPAS.DESC_TIPO_DOCUMENTO = DataUtil.NullString(dr["DESC_TIPO_DOC"]);
                        o_GEND_SOLICITUD_RPAS.id = o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS;
                        o_GEND_SOLICITUD_RPAS.title = o_GEND_SOLICITUD_RPAS.STR_EXPEDIENTE;
                        o_GEND_SOLICITUD_RPAS.start = o_GEND_SOLICITUD_RPAS.FEC_SOLICITUD.ToString("yyyy-MM-dd");
                        o_GEND_SOLICITUD_RPAS.end = o_GEND_SOLICITUD_RPAS.FEC_SOLICITUD.ToString("yyyy-MM-dd");
                        o_GEND_SOLICITUD_RPAS.color = DataUtil.NullString(dr["COLOR"]);
                        o_GEND_SOLICITUD_RPAS.data_toogle = "prueba";
                        L_GEND_SOLICITUD_RPAS.Add(o_GEND_SOLICITUD_RPAS);
                    }

                    cn.Close();
                    return L_GEND_SOLICITUD_RPAS;
                }
            }
        }

        public T_GEND_SOLICITUD_RPAS PRD_DETALLE_SOLICITUD_RPAS(string XID_SOLICITUD_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_DETALLE_SOLICITUD_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_SOLICITUD_RPAS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Solicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Version", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
                        o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS_FIN = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS_FIN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        o_GEND_SOLICITUD_RPAS.FEC_SOLICITUD = Convert.ToDateTime(dr["FEC_SOLICITUD"]);
                        o_GEND_SOLICITUD_RPAS.STR_FEC_SOLICITUD = DataUtil.NullString(dr["STR_FEC_SOLICITUD"]);
                        o_GEND_SOLICITUD_RPAS.STR_EXPEDIENTE = DataUtil.NullString(dr["STR_EXPEDIENTE"]);
                        o_GEND_SOLICITUD_RPAS.NOM_SOLICITANTE = DataUtil.NullString(dr["NOM_SOLICITANTE"]);
                        o_GEND_SOLICITUD_RPAS.DESC_TIPO_ACTIVIDAD = DataUtil.NullString(dr["DESC_TIPO_ACTIVIDAD"]);
                        o_GEND_SOLICITUD_RPAS.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_GEND_SOLICITUD_RPAS.DESC_TIPO_DOCUMENTO = DataUtil.NullString(dr["DESC_TIPO_DOC"]);
                        o_GEND_SOLICITUD_RPAS.DESC_DOC = DataUtil.NullString(dr["DESC_DOC"]);
                        o_GEND_SOLICITUD_RPAS.NUMERO_DOC = DataUtil.NullString(dr["NUMERO_DOC"]);
                        o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD = CShrapEncryption.EncryptString(dr["ID_ESTADO_SOLICITUD_RPAS"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.COLOR_ESTADO = DataUtil.NullString(dr["COLOR"]);
                        o_GEND_SOLICITUD_RPAS.DESC_ESTADO = DataUtil.NullString(dr["DESC_ESTADO"]);
                        o_GEND_SOLICITUD_RPAS.TOKEN = DataUtil.NullString(dr["TOKEN"]);
                        o_GEND_SOLICITUD_RPAS.CORREO = DataUtil.NullString(dr["CORREO"]);
                        o_GEND_SOLICITUD_RPAS.DIRECCION_SOLICITANTE = DataUtil.NullString(dr["DIRECCION_SOLICITANTE"]);
                        o_GEND_SOLICITUD_RPAS.ID_INFORME_LISTA_EVA_RPAS = DataUtil.ObjectToInt32(dr["ID_INFORME_LISTA_EVA_RPAS"]);
                        o_GEND_SOLICITUD_RPAS.ID_OFICIO_EVA_RPAS = DataUtil.ObjectToInt32(dr["ID_OFICIO_EVA_RPAS"]);

                        //REPRESENTANTE
                        o_GEND_SOLICITUD_RPAS.FULL_NAME_REP = DataUtil.NullString(dr["FULL_NAME_REP"]);
                        o_GEND_SOLICITUD_RPAS.DESC_DOC_REP = DataUtil.NullString(dr["DESC_DOC_REP"]);
                        o_GEND_SOLICITUD_RPAS.NUM_DOC_REP = DataUtil.NullString(dr["NUM_DOC_REP"]);

                        //DATOS TECNICOS
                        o_GEND_SOLICITUD_RPAS.MARCA = DataUtil.NullString(dr["MARCA"]);
                        o_GEND_SOLICITUD_RPAS.MODELO = DataUtil.NullString(dr["MODELO"]);
                        o_GEND_SOLICITUD_RPAS.NUMERO_SERIE = DataUtil.NullString(dr["NUMERO_SERIE"]);
                        o_GEND_SOLICITUD_RPAS.DESC_PAIS_FAB = DataUtil.NullString(dr["DESC_PAIS_FAB"]);
                    }

                    List<BEEvent> l_Event = new List<BEEvent>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        BEEvent o_BEEvent = new BEEvent();
                        o_BEEvent.title = "VERSION " + DataUtil.NullString(dr["RNUM"]);
                        o_BEEvent.description = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Event.Add(o_BEEvent);
                    }

                    cn.Close();
                    o_GEND_SOLICITUD_RPAS.lVersiones = l_Event;

                    return o_GEND_SOLICITUD_RPAS;
                }
            }
        }

        public T_GEND_SOLICITUD_RPAS PRD_MSOLICITUD_RPAS(string XCONT_SOLICITUD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_MSOLICITUD_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cont_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XCONT_SOLICITUD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Solicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Version", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
                        o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.FEC_SOLICITUD = Convert.ToDateTime(dr["FEC_SOLICITUD"]);
                        o_GEND_SOLICITUD_RPAS.STR_FEC_SOLICITUD = DataUtil.NullString(dr["STR_FEC_SOLICITUD"]);
                        o_GEND_SOLICITUD_RPAS.STR_EXPEDIENTE = DataUtil.NullString(dr["STR_EXPEDIENTE"]);
                        o_GEND_SOLICITUD_RPAS.NOM_SOLICITANTE = DataUtil.NullString(dr["NOM_SOLICITANTE"]);
                        o_GEND_SOLICITUD_RPAS.DESC_TIPO_ACTIVIDAD = DataUtil.NullString(dr["DESC_TIPO_ACTIVIDAD"]);
                        o_GEND_SOLICITUD_RPAS.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_GEND_SOLICITUD_RPAS.DESC_TIPO_DOCUMENTO = DataUtil.NullString(dr["DESC_TIPO_DOC"]);
                        o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD = CShrapEncryption.EncryptString(dr["ID_ESTADO_SOLICITUD_RPAS"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_SOLICITUD_RPAS.COLOR_ESTADO = DataUtil.NullString(dr["COLOR"]);
                        o_GEND_SOLICITUD_RPAS.DESC_ESTADO = DataUtil.NullString(dr["DESC_ESTADO"]);
                        o_GEND_SOLICITUD_RPAS.TOKEN = DataUtil.NullString(dr["TOKEN"]);
                        o_GEND_SOLICITUD_RPAS.CORREO = DataUtil.NullString(dr["CORREO"]);
                        o_GEND_SOLICITUD_RPAS.ID_INFORME_LISTA_EVA_RPAS = DataUtil.ObjectToInt32(dr["ID_INFORME_LISTA_EVA_RPAS"]);
                    }

                    List<BEEvent> l_Event = new List<BEEvent>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        BEEvent o_BEEvent = new BEEvent();
                        o_BEEvent.title = "VERSION " + DataUtil.NullString(dr["RNUM"]);
                        o_BEEvent.description = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_Event.Add(o_BEEvent);
                    }

                    cn.Close();
                    o_GEND_SOLICITUD_RPAS.lVersiones = l_Event;

                    return o_GEND_SOLICITUD_RPAS;

                }
            }
        }


        public Dictionary<string, object> PRD_CREATE_LISTA_EVA_RPAS(T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_CREATE_LISTA_EVA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32( CShrapEncryption.DecryptString(o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS, VariablesWeb.AuthKey) );
                    cmd.Parameters.Add("In_Cont_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32( CShrapEncryption.DecryptString(o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD, VariablesWeb.AuthKey) ) ;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32( CShrapEncryption.DecryptString(o_GEND_SOLICITUD_RPAS.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Variables.FechaHoy;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_INFORME_LISTA_EVA_RPAS PRD_SELECT_LISTA_EVA_RPAS(string XID_SOLICITUD, int ID_INFORME_LISTA_EVA_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_LISTA_EVA_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_SOLICITUD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Informe_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_INFORME_LISTA_EVA_RPAS);
                    cmd.Parameters.Add("Out_Cur_Cab_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Det_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INFORME_LISTA_EVA_RPAS o_GENM_INFORME_LISTA_EVA_RPAS = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_INFORME_LISTA_EVA_RPAS = new T_GENM_INFORME_LISTA_EVA_RPAS();
                        o_GENM_INFORME_LISTA_EVA_RPAS.XID_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_INFORME_LISTA_EVA_RPAS.XID_INFORME_LISTA_EVA_RPAS = CShrapEncryption.EncryptString(dr["ID_INFORME_LISTA_EVA_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_INFORME_LISTA_EVA_RPAS.DESC_INFORME = DataUtil.NullString(dr["DESC_INFORME"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.DESC_ANIO = DataUtil.NullString(dr["DESC_ANIO"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.NOM_TRABAJADOR_CREA = DataUtil.NullString(dr["NOM_TRABAJADOR_CREA"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.FEC_GENERA_LISTA = DataUtil.ObjectToDateTimeNull(dr["FEC_GENERA_LISTA"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.FLG_APROBADO_LISTA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_LISTA"]));
                        o_GENM_INFORME_LISTA_EVA_RPAS.FEC_APROBADO_LISTA = DataUtil.ObjectToDateTimeNull(dr["FEC_APROBADO_LISTA"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.NOM_TRABAJADOR_MOD = DataUtil.NullString(dr["NOM_TRABAJADOR_MOD"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.FEC_MODIFICA_LISTA = DataUtil.ObjectToDateTimeNull(dr["FEC_MODIFICA_LISTA"]);

                        o_GENM_INFORME_LISTA_EVA_RPAS.OBS_INFORME = DataUtil.NullString(dr["OBS_INFORME"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.FLG_SATISFACTORIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIO"]));

                        //FORMATO_LISTA
                        o_GENM_INFORME_LISTA_EVA_RPAS.CODIGO_FORMATO = DataUtil.NullString(dr["CODIGO_FORMATO"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.FEC_APRUEBA_FORMATO = DataUtil.ObjectToDateTimeNull(dr["FEC_APRUEBA_FORMATO"]);
                        o_GENM_INFORME_LISTA_EVA_RPAS.NTC_FORMATO = DataUtil.NullString(dr["NTC_FORMATO"]);

                    }

                    List<T_GEND_LISTA_EVA_RPAS> l_GEND_LISTA_EVA_RPAS = new List<T_GEND_LISTA_EVA_RPAS>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_LISTA_EVA_RPAS o_GEND_LISTA_EVA_RPAS = new T_GEND_LISTA_EVA_RPAS();
                        o_GEND_LISTA_EVA_RPAS.XID_INFORME_LISTA_EVA_RPAS = CShrapEncryption.EncryptString(dr["ID_INFORME_LISTA_EVA_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_LISTA_EVA_RPAS.XID_ITEM_LISTA_EVA_RPAS = CShrapEncryption.EncryptString(dr["ID_ITEM_LISTA_EVA_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_LISTA_EVA_RPAS.ITEM = DataUtil.NullString(dr["ITEM"]);
                        o_GEND_LISTA_EVA_RPAS.NORMA = DataUtil.NullString(dr["NORMA"]);
                        o_GEND_LISTA_EVA_RPAS.DETALLE = DataUtil.NullString(dr["DETALLE"]);
                        o_GEND_LISTA_EVA_RPAS.FLG_CALIFICACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALIFICACION"]));
                        o_GEND_LISTA_EVA_RPAS.FLG_SI = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SI"])); ;
                        o_GEND_LISTA_EVA_RPAS.FLG_NO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NO"])); ;
                        o_GEND_LISTA_EVA_RPAS.FLG_NA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NA"])); ;
                        l_GEND_LISTA_EVA_RPAS.Add(o_GEND_LISTA_EVA_RPAS);
                    }

                    cn.Close();

                    if (o_GENM_INFORME_LISTA_EVA_RPAS!=null)
                        o_GENM_INFORME_LISTA_EVA_RPAS.l_LISTA_EVA_RPAS = l_GEND_LISTA_EVA_RPAS;

                    return o_GENM_INFORME_LISTA_EVA_RPAS;

                }
            }
        }

        public Dictionary<string, object> PRD_SAVE_CHANGUE_CHECK_LIST(XElement xEleItem, T_GENM_INFORME_LISTA_EVA_RPAS objInforme)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SAVE_CHANGUE_CHECK_LIST", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_xEleItem", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItem.ToString();
                    cmd.Parameters.Add("In_Id_InformeLista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(objInforme.XID_INFORME_LISTA_EVA_RPAS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objInforme.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objInforme.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Flg_Aprobado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objInforme.FLG_APROBADO_LISTA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Variables.FechaHoy;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = Variables.FechaHoy;
                    cmd.Parameters.Add("In_Id_TrabajadorModifica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(objInforme.XID_TRABAJADOR_MODIFICA, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspector_Mod", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Fecha_Mod", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());
                    result.Add("NOM_INSPECTOR_MOD", cmd.Parameters["Out_Inspector_Mod"].Value.ToString().Trim());
                    result.Add("FEC_MOD", cmd.Parameters["Out_Fecha_Mod"].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> PRD_EMITE_INFORME_RPAS(T_GENM_INFORME_LISTA_EVA_RPAS o_GENM_INFORME_LISTA_EVA_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_EMITE_INFORME_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe_RPAS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_INFORME_LISTA_EVA_RPAS.XID_INFORME_LISTA_EVA_RPAS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_solicitud_RPAS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_INFORME_LISTA_EVA_RPAS.XID_SOLICITUD_RPAS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Desc_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.DESC_INFORME);
                    cmd.Parameters.Add("In_Id_anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_INFORME_LISTA_EVA_RPAS.XANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_INFORME_LISTA_EVA_RPAS.XTIPODOCUMENTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.NOMBRE_REPRESENTANTE);
                    cmd.Parameters.Add("In_ApePaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.APATERNO_REPRESENTANTE);
                    cmd.Parameters.Add("In_ApeMaterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.AMATERNO_REPRESENTANTE);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.DIRECCION_REPRESENTANTE);
                    cmd.Parameters.Add("In_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_INFORME_LISTA_EVA_RPAS.XID_TRABAJADOR_MODIFICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Rpas", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_INFORME_LISTA_EVA_RPAS.OBS_INFORME);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFORME_LISTA_EVA_RPAS.FLG_SATISFACTORIO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_INFORME_LISTA_EVA_RPAS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = Variables.FechaHoy;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_SOLICITUD_RPAS> PRD_PAGINA_XLS_SOLICITUD_RPAS(T_GEND_SOLICITUD_RPAS solicitud)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_PAGINA_XLS_SOLICITUD_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(solicitud.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Num_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(solicitud.NUMERO_DOC);
                    cmd.Parameters.Add("In_Nombre_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(solicitud.NOM_SOLICITANTE);
                    cmd.Parameters.Add("In_Tipo_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(solicitud.STR_TIPO_ACTIVIDAD).Length == 0 ? "0" : DataUtil.NullString(solicitud.STR_TIPO_ACTIVIDAD);
                    cmd.Parameters.Add("In_Str_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(solicitud.STR_EXPEDIENTE);
                    cmd.Parameters.Add("Out_Cur_Solicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_SOLICITUD_RPAS> l_GEND_SOLICITUD_RPAS = new List<T_GEND_SOLICITUD_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_SOLICITUD_RPAS o_T_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
                        o_T_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_RPAS"].ToString(), VariablesWeb.AuthKey);
                        o_T_GEND_SOLICITUD_RPAS.CONT_SOLICITUD = DataUtil.ObjectToInt32(dr["CONT_SOLICITUD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD"].ToString(), VariablesWeb.AuthKey);
                        o_T_GEND_SOLICITUD_RPAS.ID_SOLICITUD_RPAS = DataUtil.ObjectToInt32(dr["ID_SOLICITUD_RPAS"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.STR_EXPEDIENTE = DataUtil.NullString(dr["STR_EXPEDIENTE"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.STR_FEC_SOLICITUD = DataUtil.NullString(dr["FEC_SOLICITUD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt32(dr["ID_TIPO_DOCUMENTO"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_TIPO_DOCUMENTO = DataUtil.NullString(dr["DESC_TIPO_DOC"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.NUMERO_DOC = DataUtil.NullString(dr["NUMERO_DOC"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.NOM_SOLICITANTE = DataUtil.NullString(dr["NOM_SOLICITANTE"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.ID_TIPO_ACTIVIDAD = DataUtil.ObjectToInt32(dr["ID_TIPO_ACTIVIDAD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_TIPO_ACTIVIDAD = DataUtil.NullString(dr["DESC_TIPO_ACTIVIDAD"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.ID_ESTADO_SOLICITUD_RPAS = DataUtil.ObjectToInt32(dr["ID_ESTADO_SOLICITUD_RPAS"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_ESTADO = DataUtil.NullString(dr["DESC_ESTADO"].ToString());

                        o_T_GEND_SOLICITUD_RPAS.DESC_INFORME = DataUtil.NullString(dr["DESC_INFORME"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_ANIO_INF = DataUtil.NullString(dr["DESC_ANIO_INF"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.FEC_APROBADO_LISTA = DataUtil.ObjectToDateTimeNull(dr["FEC_APROBADO_LISTA"]);
                        o_T_GEND_SOLICITUD_RPAS.FLG_SATISFACTORIO = Convert.ToBoolean( Convert.ToInt16(dr["FLG_SATISFACTORIO"]));
                        o_T_GEND_SOLICITUD_RPAS.OBS_INFORME = DataUtil.NullString(dr["OBS_INFORME"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_OFICIO = DataUtil.NullString(dr["DESC_OFICIO"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.DESC_ANIO_OFI = DataUtil.NullString(dr["DESC_ANIO_OFI"].ToString());
                        o_T_GEND_SOLICITUD_RPAS.FEC_EMISON_OFICIO = DataUtil.ObjectToDateTimeNull(dr["FEC_EMISON"]);

                        l_GEND_SOLICITUD_RPAS.Add(o_T_GEND_SOLICITUD_RPAS);
                    }

                    cn.Close();
                    return l_GEND_SOLICITUD_RPAS;
                }
            }
        }

    }
}
