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
    public class T_GENM_DOCUMENTO_DISCREPANCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
                
        public Dictionary<string, object> prd_insert_docum_discrepancias(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_docum_discrepancias", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Docu_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DISCREPANCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION;
                    cmd.Parameters.Add("In_Fec_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_DOCUMENTO;                    
                    cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION);
                    cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC;
                    //cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC == null ? o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC : o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DOCUMENTO_DISCREPANCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());


                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_docuemnto_discrep(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_docuemnto_discrep", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Docu_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DISCREPANCIA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION;
                    cmd.Parameters.Add("In_Fec_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_DOCUMENTO;
                    //cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION == null ? o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION : o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION;
                    cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION);
                    //cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC == null ? o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC : o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC;
                    cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DOCUMENTO_DISCREPANCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());


                    return result;

                }
            }
        }

        public List<T_GENM_DOCUMENTO_DISCREPANCIA> prd_sel_pag_docu_discrep(string XID_INSPECCION, string XID_TIPO_DOCU_DISCREP, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_docu_discrep", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Tipo_Docu_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCU_DISCREP.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Doc_Discrep", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO_DISCREPANCIA> l_GENM_DOCUMENTO_DISCREPANCIA = new List<T_GENM_DOCUMENTO_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA();

                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DOCUMENTO_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_OFICIO_REFERENCIA = dr["ID_OFICIO_REFERENCIA"].ToString().Trim();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCU_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_DOCUMENTO = dr["XFECHA_DOCUMENTO"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION = dr["XFECHA_EXTENSION"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC = dr["NRO_DOC"].ToString().Trim();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DES_TIP_DOC_DISCREP = dr["DES_TIP_DOC_DISCREP"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DES_TIP_DOCU_DS = dr["DES_TIP_DOCU_DS"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XORDEN = dr["ORDEN"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());

                        l_GENM_DOCUMENTO_DISCREPANCIA.Add(o_TGENM_DOCUMENTO_DISCREPANCIA);
                    }



                    cn.Close();
                    return l_GENM_DOCUMENTO_DISCREPANCIA;
                }
            }
        }

        public List<T_GENM_DOCUMENTO_DISCREPANCIA> prd_sel_pag_docu_oficio(string XID_INSPECCION, string XNUMERO_OFICIO, string XID_TIPO_DOCU_DISCREP, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_docu_oficio", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERO_OFICIO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipo_Docu_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(XID_TIPO_DOCU_DISCREP).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(XID_TIPO_DOCU_DISCREP.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Doc_Discrep", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO_DISCREPANCIA> l_GENM_DOCUMENTO_DISCREPANCIA = new List<T_GENM_DOCUMENTO_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA();

                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DOCUMENTO_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_OFICIO_REFERENCIA = dr["ID_OFICIO_REFERENCIA"].ToString().Trim();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCU_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_DOCUMENTO = dr["XFECHA_DOCUMENTO"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION = dr["XFECHA_EXTENSION"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC = dr["NRO_DOC"].ToString().Trim();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DES_TIP_DOC_DISCREP = dr["DES_TIP_DOC_DISCREP"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DES_TIP_DOCU_DS = dr["DES_TIP_DOCU_DS"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XORDEN = dr["ORDEN"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XNUMERO_OFICIO = dr["OFICIO"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XFECHA_OFICIO = dr["XFECHA_OFICIO"].ToString();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());

                        l_GENM_DOCUMENTO_DISCREPANCIA.Add(o_TGENM_DOCUMENTO_DISCREPANCIA);
                    }



                    cn.Close();
                    return l_GENM_DOCUMENTO_DISCREPANCIA;
                }
            }
        }

        public int prd_select_valida_discrepancia(string XINSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_valida_discrepancia", cn))
                {

                    //XINSPECCION.Replace(" ","")
                    string INSPECCION = XINSPECCION.Replace(" ","").Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(XINSPECCION.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECCION);
                    cmd.Parameters.Add("Out_Doc_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    int Valida_Discrepancia = 0;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Valida_Discrepancia = Convert.ToInt32(dr["CONTADOR"].ToString().Trim());
                            
                    }

                    cn.Close();
                    return Valida_Discrepancia;

                }
            }
        }

        public int prd_select_valida_doc_discrep(string XINSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_valida_doc_discrep", cn))
                {

                    //XINSPECCION.Replace(" ","")
                    string INSPECCION = XINSPECCION.Replace(" ", "").Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(XINSPECCION.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECCION);
                    cmd.Parameters.Add("Out_Doc_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    int Valida_Doc_Discrepancia = 0;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Valida_Doc_Discrepancia = Convert.ToInt32(dr["CONT_DISCREP"].ToString().Trim());

                    }

                    cn.Close();
                    return Valida_Doc_Discrepancia;

                }
            }
        }

        public List<T_GENM_DOCUMENTO_DISCREPANCIA> prd_select_docu_discrepancia(string XDOCUMENTO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_docu_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XDOCUMENTO_DISCREPANCIA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Docu_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DOCUMENTO_DISCREPANCIA> l_TGENM_DOCUMENTO_DISCREPANCIA = new List<T_GENM_DOCUMENTO_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.ID_DOCUMENTO_DISCREPANCIA = 0;
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DOCUMENTO_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DOCUMENTO_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC = dr["NRO_DOC"].ToString().Trim();
                        o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_DOCUMENTO = DataUtil.ObjectToDateTime(dr["FEC_DOCUMENTO"]);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_EXTENSION = DataUtil.StrToDateDMY(dr["FEC_EXTENSION"]);
                        o_TGENM_DOCUMENTO_DISCREPANCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_DOCUMENTO_DISCREPANCIA.DES_TIP_DOCU_DS = dr["DES_TIP_DOCU_DS"].ToString().Trim();
                        l_TGENM_DOCUMENTO_DISCREPANCIA.Add(o_TGENM_DOCUMENTO_DISCREPANCIA);
                    }

                    cn.Close();
                    return l_TGENM_DOCUMENTO_DISCREPANCIA;

                }
            }
        }

        public Dictionary<string, object> prd_actual_docu_discrepancia(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actual_docu_discrepancia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DOCUMENTO_DISCREPANCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION;
                    cmd.Parameters.Add("In_Fec_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_DOCUMENTO;
                    cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION);
                    cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC;
                    //cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC == null ? o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC : o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_ACT;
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

        public Dictionary<string, object> prd_inserta_docu_discrep_base(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_docu_discrep_base", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Docu_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Documento_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DISCREPANCIA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION;
                    cmd.Parameters.Add("In_Fec_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_DOCUMENTO;
                    //cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION == null ? o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION : o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION;
                    cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION);
                    cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC == null ? "" : o_TGENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC;
                    //cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC == null ? o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC : o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DOCUMENTO_DISCREPANCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());


                    return result;

                }
            }
        }


    }
}
