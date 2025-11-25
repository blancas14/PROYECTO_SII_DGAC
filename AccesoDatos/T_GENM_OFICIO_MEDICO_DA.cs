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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_OFICIO_MEDICO_DA : BaseConexion
    {
        public List<T_GENM_OFICIO_MEDICO> prd_lista_oficio(string Id_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_lista_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Inspeccion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_OFICIO_MEDICO> l_Oficio = new List<T_GENM_OFICIO_MEDICO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_MEDICO();
                        o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_MEDICO"].ToString().Trim());
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_Oficio.Add(o_TGENM_OFICIO_INSPECCION);
                    }
                    
                    cn.Close();
                    return l_Oficio;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_oficio_medico(T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_oficio_medico", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION_MEDICO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Oficio_Medico", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_oficio_medico(T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_actualiza_oficio_medico", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION_MEDICO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();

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

        public List<T_GENM_OFICIO_MEDICO> prd_sel_pag_ver_oficios(string Index, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_sel_pag_ver_oficios", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_MEDICO> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_MEDICO();

                        o_TGENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO = CShrapEncryption.EncryptString(dr["ID_OFICIO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XFECHA_OFICIO = dr["XFECHA_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_REFERENCIA = dr["OFICIO_REFERENCIA"].ToString();
                        o_TGENM_OFICIO_INSPECCION.FLG_VALIDA_OFI = DataUtil.ObjectToStringTryParse(dr["FLG_VALIDA_OFI"]);
                        o_TGENM_OFICIO_INSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }



                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

        public T_GENM_OFICIO_MEDICO prd_sel_det_oficio_inspec(T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_sel_det_oficio_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_MEDICO obj_TGENM_OFICIO_INSPECCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_MEDICO();
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_MEDICO = 0;
                        obj_TGENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO = CShrapEncryption.EncryptString(dr["ID_OFICIO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_ACRONIMO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_REFERENCIA"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.SEGUIMIENTO = Convert.ToInt32(dr["SEGUIMIENTO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO = Convert.ToInt32(dr["NUMERO_OFICIO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO = dr["SIGLAS_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION = DataUtil.ObjectToDateTime(dr["FECHA_INSPECCION"]);
                        obj_TGENM_OFICIO_INSPECCION.FECHA_OFICIO = DataUtil.ObjectToDateTime(dr["FECHA_OFICIO"]);
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_1 = dr["CONSIDERACION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_2 = dr["CONSIDERACION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_1 = dr["CONCLUSION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_2 = dr["CONCLUSION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_3 = dr["CONCLUSION_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO = CShrapEncryption.EncryptString(dr["ID_FIRMA_OFICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO = dr["DIRECCION_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA = CShrapEncryption.EncryptString(dr["ID_CARGO_OFICIO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                    }

                    cn.Close();
                    return obj_TGENM_OFICIO_INSPECCION;

                }
            }
        }

        public T_GENM_OFICIO_MEDICO prd_detalle_oficio_inspec(T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_detalle_oficio_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Num_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Referencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_MEDICO obj_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_MEDICO();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_MEDICO = 0;
                        obj_TGENM_OFICIO_INSPECCION.XID_OFICIO_MEDICO = CShrapEncryption.EncryptString(dr["ID_OFICIO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_ACRONIMO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_REFERENCIA"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.SEGUIMIENTO = Convert.ToInt32(dr["SEGUIMIENTO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO = Convert.ToInt32(dr["NUMERO_OFICIO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO = dr["SIGLAS_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FECHA_OFICIO = DataUtil.ObjectToDateTime(dr["FECHA_OFICIO"]);
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_1 = dr["CONSIDERANDO_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_2 = dr["CONSIDERANDO_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_1 = dr["CONCLUSION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_2 = dr["CONCLUSION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_3 = dr["CONCLUSION_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO = CShrapEncryption.EncryptString(dr["ID_FIRMA_OFICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO = dr["DIRECCION"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA = CShrapEncryption.EncryptString(dr["ID_CARGO_OFICIO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                    }

                    List<T_GENM_OFICIO_MEDICO> l_GENM_NUMERO_OFICIO = new List<T_GENM_OFICIO_MEDICO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_OFICIO_MEDICO o_NUMERO_OFICIO_INSPECCION = new T_GENM_OFICIO_MEDICO();
                        o_NUMERO_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_MEDICO"].ToString().Trim());
                        o_NUMERO_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_NUMERO_OFICIO.Add(o_NUMERO_OFICIO_INSPECCION);
                    }
                    obj_TGENM_OFICIO_INSPECCION.l_Numero_Oficio = l_GENM_NUMERO_OFICIO;

                    List<int> l_Referencia = new List<int>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_OFICIO_MEDICO o_Referencia = new T_GENM_OFICIO_MEDICO();
                        o_Referencia.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_REFERENCIA"].ToString().Trim());
                        l_Referencia.Add(o_Referencia.ID_OFICIO_REFERENCIA);
                    }
                    obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_REF = l_Referencia;

                    cn.Close();
                    return obj_TGENM_OFICIO_INSPECCION;

                }
            }
        }

        public Dictionary<string, object> prd_update_flg_oficio(T_GENM_OFICIO_MEDICO o_Genm_Oficio_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_update_flg_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Oficio_Inspeccion.XID_OFICIO_MEDICO, VariablesWeb.AuthKey);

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

        public T_GENM_OFICIO_MEDICO prd_rpt_oficio_medico(string XID_OFICIO_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_rpt_oficio_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_OFICIO_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ofi_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dis_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_OFICIO_MEDICO o_T_GENM_OFICO_INSPECCION = new T_GENM_OFICIO_MEDICO();
                    o_T_GENM_OFICO_INSPECCION.l_T_GENM_DISCREPANCIA_MEDICO = new List<T_GENM_DISCREPANCIA_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_OFICO_INSPECCION.ID_OFICIO_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_MEDICO"]);
                        o_T_GENM_OFICO_INSPECCION.DESC_ANIO = dr["DESC_ANIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESC_DECENIO = dr["DESC_DECENIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XFECHA_OFICIO = dr["FECHA_OFICIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.SIGLAS_OFICIO = dr["SIGLAS"].ToString();
                        o_T_GENM_OFICO_INSPECCION.NOMBRE_COMPLETO_CONTACTO = dr["NOMBRE_COMPLETO_CONTACTO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESCRIPCION_CARGO_CONTACTO = dr["DESCRIPCION_CARGO_CONTACTO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESCRIPCION_ACRONIMO = dr["DESCRIPCION_ACRONIMO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DIRECCION_OFICIO = dr["DIRECCION_OFICIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESCRIPCION_TIPO_INSPECCION = dr["DESCRIPCION_TIPO_INSPECCION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XREFERENCIA = dr["REFERENCIA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CUERPO = dr["CUERPO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CONCLUSION_1 = dr["CONCLUSION_1"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CONCLUSION_2 = dr["CONCLUSION_2"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CONCLUSION_3 = dr["CONCLUSION_3"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO_FIRMA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.NUMERO_OFICIO_REFERENCIA = dr["OFICIO_REF"].ToString();
                        o_T_GENM_OFICO_INSPECCION.VALIDACION = dr["VALIDACION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CARGO_FIRMA_2 = dr["CARGO_FIRMA_2"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XID_CARGO_FIRMA = dr["CARGO_FIRMA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ABREV_NOMBRE = dr["ABREV_NOMBRE"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ABREV_FECHA = dr["ABREV_FECHA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.COPIA = dr["COPIA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ABREV_COORDI = dr["ABREVIATURA_COORDINACION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.REFERENCIA_6 = dr["ARCHIVO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.REFERENCIA_5 = dr["OFI_EMP_TINSP"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DEPENDENCIA = dr["DEPENDENCIA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DES_CARG_INSPEC = dr["DES_CARGO_INSPECTOR"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ID_CARGO_OFICIO = Convert.ToInt32(dr["ID_CARGO_FIRMA_2"].ToString());
                        o_T_GENM_OFICO_INSPECCION.OACI = dr["OACI"].ToString();

                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DISCREPANCIA_MEDICO o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO();
                        o_GENM_DISCREPANCIA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_GENM_DISCREPANCIA.DESCRIPCION_COORDINACION = dr["DESCRIPCION_COORDINACION"].ToString();
                        o_GENM_DISCREPANCIA.NUM_ORDEN = dr["ORDEN"].ToString();
                        o_GENM_DISCREPANCIA.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_GENM_DISCREPANCIA.DESCRIPCION_NORMA = dr["DESCRIPCION_NORMA"].ToString();
                        o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_GENM_DISCREPANCIA.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_DISCREPANCIA.VALOR_FECHA = dr["VALOR_FECHA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.l_T_GENM_DISCREPANCIA_MEDICO.Add(o_GENM_DISCREPANCIA);
                    }


                    cn.Close();

                    return o_T_GENM_OFICO_INSPECCION;
                }
            }
        }

    }
}
