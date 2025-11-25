using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;
using static Entidades.BEListaAsientos;

namespace AccesoDatos
{
    public class T_GENM_PV_DERIVACION_PREVALID_DA : BaseConexion
    {
        public Dictionary<string, object> Prd_Recepcionar_Derivacion(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_RECEPCIONAR_DERIVACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Derivacion_Prevalid", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_DERIVACION_PREVALID.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Recepcion", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.FEC_RECEPCION;                  

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    return result;
                }
            }
        }

        /*LISTA LOS COLABORADORES DISPONIBLES PARA LA DERIVACION*/
        public T_GENM_DERIVACION_PERMISO_AUT PRD_LISTA_COLABORADOR_DERIVA()
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_COLABORADOR_DERIVA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }
                            
                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        public List<T_GENM_PV_DERIVACION_PREVALID> Prd_Sel_Pag_Derivacion_Prevalidacion_Pv(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID, /*string xid_situacion, */int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_PAG_PREVALIDAR_DERIVACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_USUARIO_DESTINO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_visto", OracleDbType.Char, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.ID_SITUACION.ToString().Trim();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PV_DERIVACION_PREVALID> l_GENM_PV_DERIVACION_PREVALID = new List<T_GENM_PV_DERIVACION_PREVALID>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_DERIVACION_PREVALID obj_GENM_PV_DERIVACION_PREVALID = new T_GENM_PV_DERIVACION_PREVALID();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_DERIVACION_PREVALID = DataUtil.ObjectToInt32(dr["ID_PV_DERIVACION_PREVALID"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_DERIVACION_PREVALID = CShrapEncryption.EncryptString(dr["ID_PV_DERIVACION_PREVALID"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_PREVALIDAR_REV_ITEM = DataUtil.ObjectToInt32(dr["ID_PV_PREVALID_REV_ITEM"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_REV_ITEM = CShrapEncryption.EncryptString(dr["ID_PV_PREVALID_REV_ITEM"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_ORIGEN = DataUtil.ObjectToInt32(dr["ID_USUARIO_ORIGEN"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_USUARIO_ORIGEN = CShrapEncryption.EncryptString(dr["ID_USUARIO_ORIGEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.USUARIO_ORIGEN = dr["USUARIO_ORIGEN"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_AREA_EVALUACION = DataUtil.ObjectToInt32(dr["ID_PV_AREA_EVALUACION"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.AREA_EVALUACION = dr["AREA_EVALUACION"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_DESTINO = DataUtil.ObjectToInt32(dr["ID_USUARIO_DESTINO"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_USUARIO_DESTINO = CShrapEncryption.EncryptString(dr["ID_USUARIO_DESTINO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.USUARIO_DESTINO = dr["USUARIO_DESTINO"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_CATEGORIA_PREVALIDAR = DataUtil.ObjectToInt32(dr["ID_PV_CATEGORIA_PREVALIDAR"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_CATEGORIA_PREVALIDAR = CShrapEncryption.EncryptString(dr["ID_PV_CATEGORIA_PREVALIDAR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.CATEGORIA = dr["CATEGORIA"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_TIPO_ADJUNTO = DataUtil.ObjectToInt32(dr["ID_PV_TIPO_ADJUNTO"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_TIPO_ADJUNTO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_ADJUNTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.TIPO_ADJUNTO = dr["TIPO_ADJUNTO"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.OBSERVACION_DERIVACION = dr["OBSERVACION_DERIVACION"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        obj_GENM_PV_DERIVACION_PREVALID.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVACION_PREVALID.ESTADO_PREVALIDACION = dr["ESTADO_PREVALIDACION"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.STR_FEC_DERIVACION = dr["FEC_DERIVACION"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.FLG_VISTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VISTO"].ToString().Trim()));
                        obj_GENM_PV_DERIVACION_PREVALID.STR_FEC_RECEPCION = dr["FEC_RECEPCION"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.FLG_ATENDIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"].ToString().Trim()));
                        obj_GENM_PV_DERIVACION_PREVALID.OBSERVACION_RESPUESTA = dr["OBSERVACION_RESPUESTA"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.STR_FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();
                        obj_GENM_PV_DERIVACION_PREVALID.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));           
                        obj_GENM_PV_DERIVACION_PREVALID.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_PV_DERIVACION_PREVALID.Add(obj_GENM_PV_DERIVACION_PREVALID);
                    }

                    cn.Close();
                    return l_GENM_PV_DERIVACION_PREVALID;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Derivacion_Origen(BEPrevalidacionPV o_BEPrevalidacionPV, XElement xEleDerivacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_INSERT_PREVALID_DERIVACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Adjunto_1", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Adjunto_2", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Adjunto_3", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Insp_1", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Insp_2", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Insp_3", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Insp_1", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Insp_2", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Insp_3", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tit_Hab", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TIT_HAB.XID_PV_PREVALIDAR_TIT_HAB == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TIT_HAB.XID_PV_PREVALIDAR_TIT_HAB).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TIT_HAB.XID_PV_PREVALIDAR_TIT_HAB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_OpSpecs", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tripu", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Categoria_Prevalidar", OracleDbType.Int32, ParameterDirection.Input).Value = o_BEPrevalidacionPV.ID_CATEGORIA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_BEPrevalidacionPV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_BEPrevalidacionPV.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Derivacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDerivacion.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Usuario_Correo_Admin", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Tipo_Adjunto_1", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Tipo_Adjunto_2", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Tipo_Adjunto_3", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("Nombre_Insp_1", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("Nombre_Insp_2", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("Nombre_Insp_3", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Nombre_Correo_1", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("Nombre_Correo_2", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Nombre_Correo_3", cmd.Parameters[11].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Derivacion_Respuesta(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_INSERT_DERIVA_RESPUESTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Admin_E_Insp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Inspector", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Operador", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Notificar_Por_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Derivacion_Prevalid", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_DERIVACION_PREVALID, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Estado_Prevalidacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_ESTADO_PREVALIDACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Respuesta", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA;
                    cmd.Parameters.Add("In_Observacion_Respuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.OBSERVACION_RESPUESTA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Actualizar_Doc", OracleDbType.Char, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.FLG_ACTUALIZAR_DOCUMENTACION.Trim();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tit_Hab", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_TIT_HAB == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_TIT_HAB, VariablesWeb.AuthKey);                  
                    cmd.Parameters.Add("In_Id_Pais_Emision", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_PAIS_EMISION == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PAIS_EMISION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Cat_Prevali_tipo_Adj", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_PV_CAT_PREVALI_TIPO_ADJ == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Correlativo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.CORRELATIVO == null ? null : o_GENM_PV_DERIVACION_PREVALID.CORRELATIVO.ToUpper();
                    cmd.Parameters.Add("In_tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.TIPO_OPERACION == null ? null : o_GENM_PV_DERIVACION_PREVALID.TIPO_OPERACION.ToUpper();
                    cmd.Parameters.Add("In_tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.TIPO_AERONAVE == null ? null : o_GENM_PV_DERIVACION_PREVALID.TIPO_AERONAVE.ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.MATRICULA == null ? null : o_GENM_PV_DERIVACION_PREVALID.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Area_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.AREA_OPERACION == null ? null : o_GENM_PV_DERIVACION_PREVALID.AREA_OPERACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante_Pa", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_FABRICANTE_PA == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_FABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Modelo_Tipo_Aeronave_Pa", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_MODELO_TIPO_AERONAVE_PA == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_MODELO_TIPO_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Peso_Basico_Vacio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.PESO_BASICO_VACIO == null ? null : o_GENM_PV_DERIVACION_PREVALID.PESO_BASICO_VACIO;
                    cmd.Parameters.Add("In_Id_Situacion_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_SITUACION_AERONAVE == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_SITUACION_AERONAVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.XID_TIPO_LICENCIA == null ? null : CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.NUMERO_LICENCIA == null ? null : o_GENM_PV_DERIVACION_PREVALID.NUMERO_LICENCIA.ToUpper();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.NOMBRE == null ? null : o_GENM_PV_DERIVACION_PREVALID.NOMBRE.ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.APELLIDO_PATERNO == null ? null : o_GENM_PV_DERIVACION_PREVALID.APELLIDO_PATERNO.ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.APELLIDO_MATERNO == null ? null : o_GENM_PV_DERIVACION_PREVALID.APELLIDO_MATERNO.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Emision", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION == null || DataUtil.NullString(o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION).Trim().Equals(string.Empty)) ? (DateTime?)null : Convert.ToDateTime(o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION).Date;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO == null || DataUtil.NullString(o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO).Trim().Equals(string.Empty)) ? (DateTime?)null : Convert.ToDateTime(o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO).Date;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_DERIVACION_PREVALID.FEC_RESPUESTA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Usuario_Correo_Admin_E_Insp", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Nombre_Inspector", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Correo_Operador", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Notificar_Por_Correo", cmd.Parameters[5].Value.ToString().Trim());
                    return result;
                }
            }
        }


        public T_GENM_DERIVACION_PERMISO_AUT PRD_MSELECT_DERIVACION_PERMISO_AUT(T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_DERIVA_PERMISO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_DerivacionPermiso_AUT", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_DERIVACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_DerivacionPermiso_AUT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_DERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_DERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"].ToString());
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.USUARIO_SOLICITA = DataUtil.NullString(dr["USUARIO_SOLICITA"].ToString());
                    }

                    return o_GENM_DERIVACION_PERMISO_AUT_FINAL;
                }
            }
        }

        /*LISTA LA SITUACION DE COLABORACION EN LAS SOLICITUDES DE PERMISO DE VUELO*/

        public T_GENM_DERIVACION_PERMISO_AUT PRD_SITUACION_SOLICITUD_PVN(string xid_permiso_Vuelo = "", string xid_AreaEvaluadora = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SITUACION_SOLICITUD_PVN", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoAUT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_permiso_Vuelo, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Area_EvaluacionAUT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_AreaEvaluadora, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_DerivacionPermiso_AUT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();

                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    { 
                        o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                        o_GENM_DERIVACION_PERMISO_AUT.XID_DERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_DERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_DERIVACION_PERMISO_AUT.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString());
                        o_GENM_DERIVACION_PERMISO_AUT.USUARIO_SOLICITA = dr["USUARIO_SOLICITA"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.ID_PV_AREA_EVALUACION = Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString());
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FLG_RESPONDIDO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_RESPONDIDO"].ToString()));
                                o_GENM_AUTOR_EVALUACION_AUT.XID_HDERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr1["ID_HDERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_APROBADO"].ToString()));
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }

                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        //LISTA COLABORADOR JEFE
        public T_GENM_DERIVACION_PERMISO_AUT PRD_LISTA_COLABORADOR_DERIVA_JEFE()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_COLABORA_DERIVA_JEFE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_DCA", OracleDbType.Int32, ParameterDirection.Input).Value = (int)EnumJefeArea.DCA;
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }

                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        //INSERTA LA DERIVACION AL JEFE
        public Dictionary<string, object> PRD_INSERTA_DERIVACION_JEFE(T_GENM_DERIVACION_PERMISO_AUT objDerivacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERTA_DERIVACION_JEFE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_DCA", OracleDbType.Int32, ParameterDirection.Input).Value = (int)EnumJefeArea.DCA;
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDerivacion.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objDerivacion.OBSERVACION.ToUpper());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objDerivacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDerivacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDerivacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDerivacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDerivacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /// <summary>
        /// HISTORIAL DE DERIVACIONES
        /// </summary>
        /// <param name="XID_PERMISO_VUELO"></param>
        /// <param name="DateDeriva"></param>
        /// <returns></returns>
        public T_GENM_DERIVACION_PERMISO_AUT PRD_LISTA_COLABORADOR_H_DERIVA(string XID_PERMISO_VUELO, string DateDeriva)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_COLABORA_H_DERIVA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERMISO_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Deriva", OracleDbType.Varchar2, ParameterDirection.Input).Value = DateDeriva;
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }
                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;
                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        /// <summary>
        /// OBTIENE EL DETALLE DE LA DOCUMENTACION DERIVADA
        /// </summary>
        /// <param name="o_GENM_PV_DERIVACION_PREVALID"></param>
        /// <returns></returns>
        public T_GENM_PV_DERIVACION_PREVALID Prd_Obtener_Detalle_Documentacion_Derivada(T_GENM_PV_DERIVACION_PREVALID o_GENM_PV_DERIVACION_PREVALID)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_DET_DOCUMENTACION_DERIVADA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Derivacion_Prevalid", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_DERIVACION_PREVALID.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Categoria_Prevalidar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVACION_PREVALID.XID_PV_CATEGORIA_PREVALIDAR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_DERIVACION_PREVALID.FLG_TIT_HAB = dr["FLG_TIT_HAB"].ToString();
                        o_GENM_PV_DERIVACION_PREVALID.FLG_OPSPECS = dr["FLG_OPSPECS"].ToString();
                        o_GENM_PV_DERIVACION_PREVALID.FLG_AERONAVE = dr["FLG_AERONAVE"].ToString();
                        o_GENM_PV_DERIVACION_PREVALID.FLG_TRIPULACION = dr["FLG_TRIPULACION"].ToString();
                        o_GENM_PV_DERIVACION_PREVALID.FLG_ATENDIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"].ToString()));
                        o_GENM_PV_DERIVACION_PREVALID.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_DERIVACION_PREVALID.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVACION_PREVALID.OBSERVACION_RESPUESTA = dr["OBSERVACION_RESPUESTA"].ToString();
                        o_GENM_PV_DERIVACION_PREVALID.STR_FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();

                        if (o_GENM_PV_DERIVACION_PREVALID.FLG_TIT_HAB == "1")
                        {
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_TIT_HAB = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TIT_HAB"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.CORRELATIVO = dr["CORRELATIVO"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        }
                        if (o_GENM_PV_DERIVACION_PREVALID.FLG_OPSPECS == "1")
                        {
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_TIT_HAB = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TIT_HAB"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_OPSPECS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.TIPO_OPERACION = dr["TIPO_OPERACION"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.MATRICULA = dr["MATRICULA"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.AREA_OPERACION = dr["AREA_OPERACION"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        }
                        if (o_GENM_PV_DERIVACION_PREVALID.FLG_AERONAVE == "1")
                        {
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALID_AERO_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALID_AERO_FILE"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.MATRICULA = dr["MATRICULA"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                            o_GENM_PV_DERIVACION_PREVALID.XID_SITUACION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_SITUACION_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                        }
                        if (o_GENM_PV_DERIVACION_PREVALID.FLG_TRIPULACION == "1")
                        {
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_PV_PREVALID_TRIPU_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALID_TRIPU_FILE"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PV_DERIVACION_PREVALID.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.NOMBRE = dr["NOMBRE"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                            o_GENM_PV_DERIVACION_PREVALID.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString(); 
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                            o_GENM_PV_DERIVACION_PREVALID.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        }
                    }

                    cn.Close();
                    return o_GENM_PV_DERIVACION_PREVALID;
                }
            }
        }
    }
}
