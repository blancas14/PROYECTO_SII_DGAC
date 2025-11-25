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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_CERTI_OFI_PERSONAL_SEG_DA : BaseConexion
    {
        public List<T_GEND_CERTI_OFI_PERSONAL_SEG> prd_Search_Certi_Ofi_Personal_Seg(T_GEND_CERTI_OFI_PERSONAL_SEG p_Gend_Certi_Ofi_Personal_Seg, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SEARCH_CERTI_OFI_PER_SEG", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Certi_Ofi_Personal_Seg.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Certi_Ofi_Personal_Seg.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Certi_Ofi_Personal_Seg.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Flg_Vigente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Certi_Ofi_Personal_Seg.FLG_VIGENTE);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi_Personal_Seg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CERTI_OFI_PERSONAL_SEG> l_Gend_Certi_Ofi_Personal_Seg = new List<T_GEND_CERTI_OFI_PERSONAL_SEG>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CERTI_OFI_PERSONAL_SEG o_Gend_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG();
                        o_Gend_Certi_Ofi_Personal_Seg.XID_CERTI_OFI_PERSONAL_SEG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTI_OFI_PERSONAL_SEG"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Gend_Certi_Ofi_Personal_Seg.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_REVOCADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_REVOCADO"]));
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_RENOVACION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RENOVACION"]));
                        o_Gend_Certi_Ofi_Personal_Seg.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_VIGENTE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_VIGENTE"]));
                        o_Gend_Certi_Ofi_Personal_Seg.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Certi_Ofi_Personal_Seg.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[7].Value));
                        l_Gend_Certi_Ofi_Personal_Seg.Add(o_Gend_Certi_Ofi_Personal_Seg);
                    }

                    cn.Close();

                    return l_Gend_Certi_Ofi_Personal_Seg;
                }
            }
        }

        public T_GEND_CERTI_OFI_PERSONAL_SEG prd_Get_Certi_Ofi_Personal_Seg(string XID_CERTI_OFI_PERSONAL_SEG, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_GET_CERTI_OFI_PERSONAL_SEG", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certi_Ofi_Personal_Seg", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_CERTI_OFI_PERSONAL_SEG, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi_Personal_Seg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_CERTI_OFI_PERSONAL_SEG oGendCertiOfiPersonalSeg = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds); 

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGendCertiOfiPersonalSeg = new T_GEND_CERTI_OFI_PERSONAL_SEG();
                        oGendCertiOfiPersonalSeg.XID_CERTI_OFI_PERSONAL_SEG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTI_OFI_PERSONAL_SEG"]), VariablesWeb.AuthKey);
                        oGendCertiOfiPersonalSeg.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        oGendCertiOfiPersonalSeg.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        oGendCertiOfiPersonalSeg.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        oGendCertiOfiPersonalSeg.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        oGendCertiOfiPersonalSeg.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        oGendCertiOfiPersonalSeg.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        oGendCertiOfiPersonalSeg.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        oGendCertiOfiPersonalSeg.URL_ADJUNTO_CERTI_OFI = DataUtil.ObjectToString(dr["URL_ADJUNTO_CERTI_OFI"]);
                        oGendCertiOfiPersonalSeg.COD_CERTIFICACION_OFICIALES = DataUtil.ObjectToString(dr["COD_CERTIFICACION_OFICIALES"]);
                        oGendCertiOfiPersonalSeg.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGendCertiOfiPersonalSeg.XFEC_ACT = DataUtil.ObjectToString(dr["FEC_ACT"]);
                        oGendCertiOfiPersonalSeg.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                    }

                    cn.Close();

                    return oGendCertiOfiPersonalSeg;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Certi_Ofi_Personal_Seg(T_GEND_CERTI_OFI_PERSONAL_SEG o_Gend_Certi_Ofi_Personal_Seg)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_UPDATE_CERTI_OFI_PER_SEG", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Certi_Ofi_Personal_Seg", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Certi_Ofi_Personal_Seg.XID_CERTI_OFI_PERSONAL_SEG, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Certi_Ofi_Personal_Seg.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Certi_Ofi_Personal_Seg.OBSERVACION;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Certi_Ofi_Personal_Seg.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Certi_Ofi_Personal_Seg.FEC_ACT;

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

        public List<T_GEND_CERTI_OFI_PERSONAL_SEG> prd_Select_Certi_Ofi_Personal_Seg(string XID_CERTIFICACION_OFICIALES, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACION_OFICIALES.PRD_SELECT_CERTI_OFI_PER_SEG", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Certificacion_Oficiales", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CERTIFICACION_OFICIALES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Certi_Ofi_Per_Seg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CERTI_OFI_PERSONAL_SEG> l_Gend_Certi_Ofi_Personal_Seg = new List<T_GEND_CERTI_OFI_PERSONAL_SEG>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CERTI_OFI_PERSONAL_SEG o_Gend_Certi_Ofi_Personal_Seg = new T_GEND_CERTI_OFI_PERSONAL_SEG();
                        o_Gend_Certi_Ofi_Personal_Seg.XID_CERTI_OFI_PERSONAL_SEG = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTI_OFI_PERSONAL_SEG"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.XID_CERTIFICACION_OFICIALES = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CERTIFICACION_OFICIALES"]), VariablesWeb.AuthKey);
                        o_Gend_Certi_Ofi_Personal_Seg.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Gend_Certi_Ofi_Personal_Seg.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Gend_Certi_Ofi_Personal_Seg.URL_ADJUNTO_CERTI_OFI = DataUtil.ObjectToString(dr["URL_ADJUNTO_CERTI_OFI"]);
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_REVOCADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_REVOCADO"]));
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_RENOVACION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RENOVACION"]));
                        o_Gend_Certi_Ofi_Personal_Seg.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Certi_Ofi_Personal_Seg.Add(o_Gend_Certi_Ofi_Personal_Seg);
                    }

                    cn.Close();

                    return l_Gend_Certi_Ofi_Personal_Seg;
                }
            }
        }
    }
}
