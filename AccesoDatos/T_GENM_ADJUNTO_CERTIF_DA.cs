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
    public class T_GENM_ADJUNTO_CERTIF_DA : BaseConexion
    {
        public List<T_GENM_ADJUNTO_CERTIF> prd_select_adjuntosjpc(string xid_respuesta_reunion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_select_adjuntosjpc", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Respuestaatencion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_respuesta_reunion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Adjuntos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ADJUNTO_CERTIF> l_GENM_ADJUNTO_CERTIF = new List<T_GENM_ADJUNTO_CERTIF>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ADJUNTO_CERTIF o_GENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF();
                        o_GENM_ADJUNTO_CERTIF.XID_ADJUNTO_CERTIF = CShrapEncryption.EncryptString(dr["ID_ADJUNTO_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ADJUNTO_CERTIF.XID_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ADJUNTO_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO"].ToString().Trim();
                        o_GENM_ADJUNTO_CERTIF.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        o_GENM_ADJUNTO_CERTIF.STR_FEC_REG = dr["STR_FEC_REG"].ToString().Trim();
                        o_GENM_ADJUNTO_CERTIF.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_ADJUNTO_CERTIF.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ADJUNTO_CERTIF.Add(o_GENM_ADJUNTO_CERTIF);
                    }

                    cn.Close();
                    return l_GENM_ADJUNTO_CERTIF;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_documento(T_GENM_ADJUNTO_CERTIF o_GENM_ADJUNTO_CERTIF)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_documentojpc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ReunionRespuesta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_ADJUNTO_CERTIF.XID_RESPUESTA_REUNION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nom_Adjunto", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_ADJUNTO_CERTIF.DESC_ADJUNTO.ToString().Trim();
                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_ADJUNTO_CERTIF.NOM_FILE.ToString().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_ADJUNTO_CERTIF.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_ADJUNTO_CERTIF.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_ADJUNTO_CERTIF.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_ADJUNTO_CERTIF.FEC_ACT;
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

        public T_GENM_ADJUNTO_CERTIF prd_detalle_documento(T_GENM_ADJUNTO_CERTIF o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_detalle_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Adjunto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Documento.XID_ADJUNTO_CERTIF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ADJUNTO_CERTIF obj_Genm_Documento = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Documento = new T_GENM_ADJUNTO_CERTIF();
                        obj_Genm_Documento.XID_ADJUNTO_CERTIF = CShrapEncryption.EncryptString(dr["ID_ADJUNTO_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Documento.DESC_ADJUNTO = dr["DESC_ADJUNTO"].ToString().Trim();
                        obj_Genm_Documento.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        obj_Genm_Documento.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();
                    return obj_Genm_Documento;
                }
            }
        }

        public Dictionary<string, object> prd_elimina_Adjunto(T_GENM_ADJUNTO_CERTIF objAdjunto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_remove_adjunto", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Adjunto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objAdjunto.XID_ADJUNTO_CERTIF.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objAdjunto.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objAdjunto.FEC_ACT;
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

        public List<T_GENM_ADJUNTO_CERTIF> prd_view_adjuntos_expediente(string xid_certif_reunion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_view_adjuntosjpc", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CertifReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_certif_reunion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Adjuntos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ADJUNTO_CERTIF> l_GENM_ADJUNTO_CERTIF = new List<T_GENM_ADJUNTO_CERTIF>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ADJUNTO_CERTIF o_GENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF();
                        o_GENM_ADJUNTO_CERTIF.XID_ADJUNTO_CERTIF = CShrapEncryption.EncryptString(dr["ID_ADJUNTO_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ADJUNTO_CERTIF.XID_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_ADJUNTO_CERTIF.DESC_ADJUNTO = dr["DESC_ADJUNTO"].ToString().Trim();
                        o_GENM_ADJUNTO_CERTIF.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        o_GENM_ADJUNTO_CERTIF.STR_FEC_REG = dr["STR_FEC_REG"].ToString().Trim();
                        o_GENM_ADJUNTO_CERTIF.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_ADJUNTO_CERTIF.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ADJUNTO_CERTIF.Add(o_GENM_ADJUNTO_CERTIF);
                    }

                    cn.Close();
                    return l_GENM_ADJUNTO_CERTIF;
                }
            }
        }

        public T_GENM_ADJUNTO_CERTIF prd_det_respuesta(string xid_certif_reuniones)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_detalle_respuesta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CertifReuniones", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_certif_reuniones, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Respuesta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ADJUNTO_CERTIF obj_Genm_Documento = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Documento = new T_GENM_ADJUNTO_CERTIF();
                        obj_Genm_Documento.XID_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Documento.DESC_TRAMITE = dr["DESC_TRAMITE"].ToString().Trim();
                        obj_Genm_Documento.STR__FEC_OFICIO = dr["STR_FEC_OFICIO"].ToString().Trim();
                        obj_Genm_Documento.RESUMEN_RESPUESTA = dr["RESUMEN_RESPUESTA"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Genm_Documento;
                }
            }
        }

        


    }
}
