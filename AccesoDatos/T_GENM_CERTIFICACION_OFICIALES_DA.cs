using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CERTIFICACION_OFICIALES_DA : BaseConexion
    {
        public List<T_GENM_CERTIFICACION_OFICIALES> prd_search_certificacion_oficiales(T_GENM_CERTIFICACION_OFICIALES p_Genm_Certificacion_Oficiales, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SEARCH_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Rap_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Certificacion_Oficiales.XID_RAP_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Certificacion_Oficiales.XID_ESTADO_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Certificacion_Oficiales.XID_CIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Expedicion_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.XFECHA_EXPEDICION_DESDE;
                    cmd.Parameters.Add("In_Fecha_Expedicion_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.XFECHA_EXPEDICION_HASTA;
                    cmd.Parameters.Add("In_Cod_Certificacion_Oficiales", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.COD_CERTIFICACION_OFICIALES;
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Certificacion_Oficiales.FLG_ESTADO); 
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIFICACION_OFICIALES> lGenmCertificacionOficiales = new List<T_GENM_CERTIFICACION_OFICIALES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION_OFICIALES oGenmCertificacionOficiales = new T_GENM_CERTIFICACION_OFICIALES();
                        oGenmCertificacionOficiales.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        oGenmCertificacionOficiales.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        oGenmCertificacionOficiales.ID_ESTADO_CERTI_OFI = DataUtil.ObjectToInt(dr["ID_ESTADO_CERTI_OFI"]);
                        oGenmCertificacionOficiales.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        oGenmCertificacionOficiales.DESC_RAP_CERTI_OFI = DataUtil.ObjectToString(dr["DESC_RAP_CERTI_OFI"]);
                        oGenmCertificacionOficiales.COD_CERTIFICACION_OFICIALES = DataUtil.ObjectToString(dr["COD_CERTIFICACION_OFICIALES"]);
                        oGenmCertificacionOficiales.XFECHA_EXPEDICION = DataUtil.ObjectToString(dr["FECHA_EXPEDICION"]);
                        oGenmCertificacionOficiales.XFECHA_VENCIMIENTO = DataUtil.ObjectToString(dr["FECHA_VENCIMIENTO"]);
                        oGenmCertificacionOficiales.DESC_ESTADO_CERTI_OFI = DataUtil.ObjectToString(dr["DESC_ESTADO_CERTI_OFI"]);
                        oGenmCertificacionOficiales.DESC_CIUDAD = DataUtil.ObjectToString(dr["DESC_CIUDAD"]);
                        oGenmCertificacionOficiales.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmCertificacionOficiales.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[12].Value));
                        lGenmCertificacionOficiales.Add(oGenmCertificacionOficiales);
                    }

                    cn.Close();

                    return lGenmCertificacionOficiales;
                }
            }
        }

        public T_GENM_CERTIFICACION_OFICIALES prd_get_certificacion_oficiales(string XID_CERTIFICACION_OFICIALES, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_GET_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion_Oficiales", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi_Hab_EPT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi_Personal_Seg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales = null;
                    List<T_GEND_CERTI_OFI_PERSONAL_SEG> l_Gend_Certi_Ofi_Personal_Seg = new List<T_GEND_CERTI_OFI_PERSONAL_SEG>();
                    List<T_GEND_CERTI_OFI_HAB_EPT> l_Gend_Certi_Ofi_Hab_EPT = new List<T_GEND_CERTI_OFI_HAB_EPT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds); 

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_CERTI_OFI_PERSONAL_SEG o_Gend_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG();
                        o_Gend_Certi_Ofi_Personal_Seg.XID_CERTI_OFI_PERSONAL_SEG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTI_OFI_PERSONAL_SEG"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Gend_Certi_Ofi_Personal_Seg.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.URL_ADJUNTO_CERTI_OFI = DataUtil.ObjectToString(dr["URL_ADJUNTO_CERTI_OFI"]);
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_REVOCADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_REVOCADO"]));
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_RENOVACION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RENOVACION"]));
                        o_Gend_Certi_Ofi_Personal_Seg.XFEC_ACT = DataUtil.ObjectToString(dr["FEC_ACT"]);
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Certi_Ofi_Personal_Seg.Add(o_Gend_Certi_Ofi_Personal_Seg);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_CERTI_OFI_HAB_EPT o_Gend_Certi_Ofi_Hab_EPT = new T_GEND_CERTI_OFI_HAB_EPT();
                        o_Gend_Certi_Ofi_Hab_EPT.XID_CERTI_OFI_HAB_EPT = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTI_OFI_HAB_EPT"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Hab_EPT.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Hab_EPT.XID_HABILITACION_EPT = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_HABILITACION_EPT"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Hab_EPT.DESC_HABILITACION_EPT = DataUtil.ObjectToString(dr["DESC_HABILITACION_EPT"]);
                        o_Gend_Certi_Ofi_Hab_EPT.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Certi_Ofi_Hab_EPT.Add(o_Gend_Certi_Ofi_Hab_EPT);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES();
                        o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        o_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Certificacion_Oficiales.XID_RAP_CERTI_OFI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RAP_CERTI_OFI"]), VariablesWeb.AuthKey);
                        o_Genm_Certificacion_Oficiales.XID_CIUDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CIUDAD"]), VariablesWeb.AuthKey);
                        o_Genm_Certificacion_Oficiales.ID_ESTADO_CERTI_OFI = DataUtil.ObjectToInt(dr["ID_ESTADO_CERTI_OFI"]);
                        o_Genm_Certificacion_Oficiales.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Certificacion_Oficiales.DESC_RAP_CERTI_OFI = DataUtil.ObjectToString(dr["DESC_RAP_CERTI_OFI"]);
                        o_Genm_Certificacion_Oficiales.COD_CERTIFICACION_OFICIALES = DataUtil.ObjectToString(dr["COD_CERTIFICACION_OFICIALES"]);
                        o_Genm_Certificacion_Oficiales.XFECHA_EXPEDICION = DataUtil.ObjectToString(dr["FECHA_EXPEDICION"]);
                        o_Genm_Certificacion_Oficiales.XFECHA_VENCIMIENTO = DataUtil.ObjectToString(dr["FECHA_VENCIMIENTO"]);
                        o_Genm_Certificacion_Oficiales.DESC_CIUDAD = DataUtil.ObjectToString(dr["DESC_CIUDAD"]);
                        o_Genm_Certificacion_Oficiales.DESC_ESTADO_CERTI_OFI = DataUtil.ObjectToString(dr["DESC_ESTADO_CERTI_OFI"]);
                        o_Genm_Certificacion_Oficiales.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"]);
                        o_Genm_Certificacion_Oficiales.VIGENCIA = DataUtil.ObjectToInt(dr["VIGENCIA"]);
                        o_Genm_Certificacion_Oficiales.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Certificacion_Oficiales.XFEC_REG = DataUtil.ObjectToString(dr["FEC_REG"]);
                        o_Genm_Certificacion_Oficiales.XFEC_ACT = DataUtil.ObjectToString(dr["FEC_ACT"]);
                        o_Genm_Certificacion_Oficiales.List_Certi_Ofi_Personal_Seg = l_Gend_Certi_Ofi_Personal_Seg;
                        o_Genm_Certificacion_Oficiales.List_Certi_Ofi_Hab_EPT = l_Gend_Certi_Ofi_Hab_EPT;
                        o_Genm_Certificacion_Oficiales.XIDS_HABILITACION_EPT = l_Gend_Certi_Ofi_Hab_EPT.Select(x => x.XID_HABILITACION_EPT).ToList();
                    }

                    cn.Close();

                    return o_Genm_Certificacion_Oficiales;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_PERSONA_JURIDICA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> lGenmPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA oGenmPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        oGenmPersonaJuridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        oGenmPersonaJuridica.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        lGenmPersonaJuridica.Add(oGenmPersonaJuridica);
                    }

                    cn.Close();

                    return lGenmPersonaJuridica;
                }
            }
        }

        public Dictionary<string, object> prd_insert_certificacion_oficiales(T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_INSERT_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Rap_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_RAP_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_CIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Vigencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.VIGENCIA;
                    cmd.Parameters.Add("In_Xml_Habilitacion_EPT", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Certificacion_Oficiales.XIDS_HABILITACION_EPT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Certi_Ofi_Personal_Seg", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Certificacion_Oficiales.List_Certi_Ofi_Personal_Seg, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.FEC_REG;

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

        public Dictionary<string, object> prd_update_certificacion_oficiales(T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_UPDATE_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Certificacion_Oficiales", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Certi_Ofi_Personal_Seg", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Certificacion_Oficiales.List_Certi_Ofi_Personal_Seg, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.FEC_ACT;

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

        public Dictionary<string, object> prd_Save_Certificacion_Oficiales(T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SAVE_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Certificacion_Oficiales", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.ID_ESTADO_CERTI_OFI;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.OBSERVACION;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.FEC_ACT;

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

        public Dictionary<string, object> prd_Delete_Certificacion_Oficiales(T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_DELETE_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Certificacion_Oficiales", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion_Oficiales.XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.OBSERVACION;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion_Oficiales.FEC_ACT;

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

        public T_GENM_CERTIFICACION_OFICIALES prd_get_certi_ofi_x_codigo(string COD_CERTIFICACION_OFICIALES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_GET_CERTI_OFI_X_CODIGO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cod_Certificacion_Oficiales", OracleDbType.Varchar2, ParameterDirection.Input).Value = COD_CERTIFICACION_OFICIALES;
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CERTIFICACION_OFICIALES oGenmCertificacionOficiales = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmCertificacionOficiales = new T_GENM_CERTIFICACION_OFICIALES();
                        oGenmCertificacionOficiales.ID_CERTIFICACION_OFICIALES = DataUtil.ObjectToInt32(dr["ID_CERTIFICACION_OFICIALES"]);
                        oGenmCertificacionOficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        oGenmCertificacionOficiales.ID_RAP_CERTI_OFI = DataUtil.ObjectToInt32(dr["ID_RAP_CERTI_OFI"]);
                        oGenmCertificacionOficiales.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        oGenmCertificacionOficiales.DESC_RAP_CERTI_OFI = DataUtil.ObjectToString(dr["DESC_RAP_CERTI_OFI"]);
                        oGenmCertificacionOficiales.COD_CERTIFICACION_OFICIALES = DataUtil.ObjectToString(dr["COD_CERTIFICACION_OFICIALES"]);
                        oGenmCertificacionOficiales.XFECHA_EXPEDICION = DataUtil.ObjectToString(dr["FECHA_EXPEDICION"]);
                        oGenmCertificacionOficiales.XFECHA_VENCIMIENTO = DataUtil.ObjectToString(dr["FECHA_VENCIMIENTO"]);
                        oGenmCertificacionOficiales.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oGenmCertificacionOficiales;
                }
            }
        }

        public List<T_GENM_CIUDAD> prd_select_ciudad_aerodromo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_CIUDAD_AERODROMO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_Genm_Ciudad = new T_GENM_CIUDAD();
                        o_Genm_Ciudad.XCIUDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CIUDAD"]), VariablesWeb.AuthKey);
                        o_Genm_Ciudad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Ciudad.Add(o_Genm_Ciudad);
                    }

                    cn.Close();

                    return l_Genm_Ciudad;
                }
            }
        }

        public List<BETreeView> prd_Search_Repo_Certi_Ofi(T_AUX_REPO_CERTI_OFI p_Aux_Repo_Certi_Ofi)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SEARCH_REPO_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Parent_Id", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.StringReturnCero(p_Aux_Repo_Certi_Ofi.id);
                    cmd.Parameters.Add("In_Nivel", OracleDbType.Int32, ParameterDirection.Input).Value = p_Aux_Repo_Certi_Ofi.nivel;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Aux_Repo_Certi_Ofi.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Rap_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Aux_Repo_Certi_Ofi.XID_RAP_CERTI_OFI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Aux_Repo_Certi_Ofi.XID_CIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Desc_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Aux_Repo_Certi_Ofi.DESC_ANO;
                    cmd.Parameters.Add("In_Desc_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Aux_Repo_Certi_Ofi.DESC_MES;
                    cmd.Parameters.Add("Out_Cur_Repo_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETreeView> l_Be_Tree_View = new List<BETreeView>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETreeView o_Be_Tree_View = new BETreeView();
                        o_Be_Tree_View.id = DataUtil.ObjectToString(dr["ID"]);
                        o_Be_Tree_View.title = DataUtil.ObjectToString(dr["TITLE"]);
                        o_Be_Tree_View.parentId = DataUtil.ObjectToString(dr["PARENT_ID"]);
                        o_Be_Tree_View.hasChildren = DataUtil.StringToBool(DataUtil.ObjectToString(dr["HAS_CHILDREN"]));
                        o_Be_Tree_View.nivel = DataUtil.ObjectToInt(dr["NIVEL"]);
                        l_Be_Tree_View.Add(o_Be_Tree_View);
                    }

                    cn.Close(); 

                    return l_Be_Tree_View;
                }
            }
        }

        public List<T_GENM_CERTIFICACION_OFICIALES> prd_Zip_Repo_Certi_Ofi(T_GENM_CERTIFICACION_OFICIALES p_Genm_Certificacion_Oficiales)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_ZIP_REPO_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Rap_Certi_Ofi", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.ID_CIUDAD;
                    cmd.Parameters.Add("In_Desc_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.DESC_ANO;
                    cmd.Parameters.Add("In_Desc_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Certificacion_Oficiales.DESC_MES;
                    cmd.Parameters.Add("Out_Cur_Repo_Certi_Ofi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIFICACION_OFICIALES> l_Genm_Certificacion_Oficiales = new List<T_GENM_CERTIFICACION_OFICIALES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION_OFICIALES o_Genm_Certificacion_Oficiales = new T_GENM_CERTIFICACION_OFICIALES();
                        o_Genm_Certificacion_Oficiales.ID_CERTIFICACION_OFICIALES = DataUtil.ObjectToInt32(dr["ID_CERTIFICACION_OFICIALES"]);
                        o_Genm_Certificacion_Oficiales.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Genm_Certificacion_Oficiales.ID_RAP_CERTI_OFI = DataUtil.ObjectToInt32(dr["ID_RAP_CERTI_OFI"]);
                        o_Genm_Certificacion_Oficiales.ID_CIUDAD = DataUtil.ObjectToInt32(dr["ID_CIUDAD"]);
                        o_Genm_Certificacion_Oficiales.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Certificacion_Oficiales.DESC_RAP_CERTI_OFI = DataUtil.ObjectToString(dr["DESC_RAP_CERTI_OFI"]);
                        o_Genm_Certificacion_Oficiales.DESC_CIUDAD = DataUtil.ObjectToString(dr["DESC_CIUDAD"]);
                        o_Genm_Certificacion_Oficiales.COD_CERTIFICACION_OFICIALES = DataUtil.ObjectToString(dr["COD_CERTIFICACION_OFICIALES"]);
                        o_Genm_Certificacion_Oficiales.XFECHA_EXPEDICION = DataUtil.ObjectToString(dr["FECHA_EXPEDICION"]);
                        o_Genm_Certificacion_Oficiales.DESC_ANO = DataUtil.ObjectToString(dr["DESC_ANO"]);
                        o_Genm_Certificacion_Oficiales.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Certificacion_Oficiales.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Certificacion_Oficiales.Add(o_Genm_Certificacion_Oficiales);
                    }

                    cn.Close();

                    return l_Genm_Certificacion_Oficiales;
                }
            }
        }

        public List<T_MAE_ANO> prd_Select_Ano()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_ANO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_Mae_Ano = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Mae_Ano = new T_MAE_ANO();
                        o_Mae_Ano.XANO = DataUtil.ObjectToString(dr["ANO"]);
                        o_Mae_Ano.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Ano.Add(o_Mae_Ano);
                    }

                    cn.Close();

                    return l_Mae_Ano;
                }
            }
        }

        public List<T_MAE_MES> prd_Select_Mes()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_MES", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MES> l_Mae_Mes = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_Mae_Mes = new T_MAE_MES();
                        o_Mae_Mes.XMES = DataUtil.ObjectToString(dr["MES"]);
                        o_Mae_Mes.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Mes.Add(o_Mae_Mes);
                    }

                    cn.Close();

                    return l_Mae_Mes;
                }
            }
        }

        public List<T_GENM_CIUDAD> prd_Select_Ciudad_Certi_Ofi()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_CIUDAD_CERTI_OFI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_Genm_Ciudad = new T_GENM_CIUDAD();
                        o_Genm_Ciudad.XCIUDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CIUDAD"]), VariablesWeb.AuthKey);
                        o_Genm_Ciudad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Ciudad.Add(o_Genm_Ciudad);
                    }

                    cn.Close();

                    return l_Genm_Ciudad;
                }
            }
        }
    }
}
