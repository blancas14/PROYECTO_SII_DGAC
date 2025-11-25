using AccesoDatos.Base;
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
    public class T_GENM_RESOLUCION_CERTIF_DA : BaseConexion
    {
        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_CERTIFICACION_RD(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_RD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }  
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_PERMISOS_OPERACION(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_PO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_PERMISO_OPERACION"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_PERMISO_OPERACION"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_LISTA_CAPACIDADES(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_LC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_LISTA_CAPACIDADES"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_LISTA_CAPACIDADES"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_AUTORIZACION_FUNCIONAMIENTO(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_AF", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_AUTORIZACION_FUNC"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_AUTORIZACION_FUNC"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_ESPECIFICACIONES_INSTRUCCION(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_EI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_ESPECIF_INSTRUC"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_ESPECIF_INSTRUC"].ToString().Trim();

                    }
                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_ESPECIFICACIONES_OPERACION(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_EO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_ESPECIF_OPERACION"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_ESPECIF_OPERACION"].ToString().Trim();
                    }
                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_ESPECIFICACIONES_ENTRENAMIENTO(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_EE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_ESPECIF_ENTRENA"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_ESPECIF_ENTRENA"].ToString().Trim();
                    }
                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_APROBACION_ESPECIFICA(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_AE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_APROBACION_ESPECI"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_APROBACION_ESPECI"].ToString().Trim();
                    }
                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_MESELECT_REPORTE_CIERRE_CERTIFICACION(string XCERTIFICACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_MESELECT_CERTIFICACION_RCC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCERTIFICACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_GENM_RESOLUCION_CERTIF = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        obj_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO_RPT_CIERRE_CERTIF"].ToString().Trim();
                        obj_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE_RPT_CIERRE_CERTIF"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public List<T_GENM_RESOLUCION_CERTIF> PRD_SELECT_ADJUNTO_RPT_CIERRE_CERTIF(string XCERTIFICACION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_SEL_ADJ_RPT_CIERRE_CERTIF", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_CERTIFICACION", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCERTIFICACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Adjunto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESOLUCION_CERTIF> l_GENM_RESOLUCION_CERTIF = new List<T_GENM_RESOLUCION_CERTIF>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESOLUCION_CERTIF o_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();
                        o_GENM_RESOLUCION_CERTIF.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO"].ToString().Trim();
                        o_GENM_RESOLUCION_CERTIF.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        o_GENM_RESOLUCION_CERTIF.STR_FEC_REG = dr["STR_FEC_REG"].ToString().Trim();
                        o_GENM_RESOLUCION_CERTIF.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_RESOLUCION_CERTIF.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_RESOLUCION_CERTIF.Add(o_GENM_RESOLUCION_CERTIF);
                    }

                    cn.Close();
                    return l_GENM_RESOLUCION_CERTIF;
                }
            }
        }

        public T_GENM_RESOLUCION_CERTIF PRD_DETALLE_DOCUMENTO_RCC(T_GENM_RESOLUCION_CERTIF o_Genm_Documento_RCC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_DETALLE_DOCUMENTO_RCC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Resolucion_Certif", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Documento_RCC.XID_RESOLUCION_CERTIF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESOLUCION_CERTIF obj_Genm_Documento_RCC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Documento_RCC = new T_GENM_RESOLUCION_CERTIF();
                        obj_Genm_Documento_RCC.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Documento_RCC.DESC_ADJUNTO = dr["DESC_ADJUNTO"].ToString().Trim();
                        obj_Genm_Documento_RCC.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        obj_Genm_Documento_RCC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();
                    return obj_Genm_Documento_RCC;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERTA_DOCUMENTO_RPT_CIERRE_CERTIFICACION(T_GENM_RESOLUCION_CERTIF o_GENM_RESOLUCION_CERTIF)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_INSERTA_RPT_CIERRE_CERTIF", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nom_Adjunto", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_RESOLUCION_CERTIF.DESC_ADJUNTO.ToString().Trim();
                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_RESOLUCION_CERTIF.NOM_FILE.ToString().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RESOLUCION_CERTIF.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_RESOLUCION_CERTIF.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RESOLUCION_CERTIF.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_RESOLUCION_CERTIF.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", Convert.ToString(cmd.Parameters[9].Value).Trim());

                    return result;
                }
            }
        }
    }
}
