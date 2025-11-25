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
    public class T_GENM_COMPONENTE_FALLA_IDS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_comp_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_comp_falla_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Codigo_Ata", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_CODIGO_ATA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Sistema", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.SISTEMA == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.SISTEMA.Trim().ToUpper();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NOMBRE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_SERIE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_PARTE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_PARTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSO_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSO_HORA);
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSO_MINUTO);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.FABRICANTE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.FABRICANTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.MODELO == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.MODELO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Componente_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_PARTE_IDS == null ? o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_PARTE_IDS : CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_PARTE_IDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_COMPONENTE_FALLA_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sub_Codigo_Ata", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.XID_SUB_CODIGO_ATA == "0" ? null : CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_SUB_CODIGO_ATA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[17].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GENM_COMPONENTE_FALLA_IDS> prd_select_componente_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_select_componente_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Componente_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COMPONENTE_FALLA_IDS> l_Genm_Componente = new List<T_GENM_COMPONENTE_FALLA_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COMPONENTE_FALLA_IDS o_Genm_Componente = new T_GENM_COMPONENTE_FALLA_IDS();
                        o_Genm_Componente.XID_COMPONENTE_FALLA_IDS = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_FALLA_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Componente.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Componente.XID_COMPONENTE_PARTE_IDS = CShrapEncryption.EncryptString(dr["ID_COMPONENTE_PARTE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Componente.XID_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_CODIGO_ATA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Componente.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Componente.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Componente.NOMBRE = dr["NOMBRE"].ToString();
                        o_Genm_Componente.SISTEMA = dr["SISTEMA"].ToString();
                        o_Genm_Componente.FABRICANTE = dr["FABRICANTE"].ToString();
                        o_Genm_Componente.MODELO = dr["MODELO"].ToString();                        
                        o_Genm_Componente.TSN_HORA = Convert.ToInt32(dr["TSN_HORA"].ToString());
                        o_Genm_Componente.TSN_MINUTO = Convert.ToInt32(dr["TSN_MINUTO"].ToString());
                        o_Genm_Componente.TSO_HORA = Convert.ToInt32(dr["TSO_HORA"].ToString());
                        o_Genm_Componente.TSO_MINUTO = Convert.ToInt32(dr["TSO_MINUTO"].ToString());
                        o_Genm_Componente.XID_SUB_CODIGO_ATA = CShrapEncryption.EncryptString(dr["ID_SUB_CODIGO_ATA"].ToString(), VariablesWeb.AuthKey);
                        l_Genm_Componente.Add(o_Genm_Componente);
                    }

                    cn.Close();
                    return l_Genm_Componente;
                }
            }
        }

        public Dictionary<string, object> prd_update_comp_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_comp_falla_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Comp_Falla_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_FALLA_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Codigo_Ata", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_CODIGO_ATA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Sistema", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.SISTEMA == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.SISTEMA.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NOMBRE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_SERIE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_PARTE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.NUMERO_PARTE.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSO_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSO_HORA);
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_COMPONENTE_FALLA_IDS.TSO_MINUTO);
                    cmd.Parameters.Add("In_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.FABRICANTE == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.FABRICANTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.MODELO == null ? "" : o_T_GENM_COMPONENTE_FALLA_IDS.MODELO.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_Id_Componente_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_PARTE_IDS == null ? o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_PARTE_IDS : CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_PARTE_IDS, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_COMPONENTE_FALLA_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sub_Codigo_Ata", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.XID_SUB_CODIGO_ATA == "0" ? null : CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_SUB_CODIGO_ATA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[17].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[18].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_delete_comp_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_delete_comp_falla_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Comp_Falla_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_FALLA_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.FEC_ACT;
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

        public Dictionary<string, object> prd_inserta_archivo_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_archivo_falla_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.ID_AERONAVE_IDS;
                    cmd.Parameters.Add("In_Id_Codigo_Ata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.XID_CODIGO_ATA.Trim();
                    cmd.Parameters.Add("In_Id_Sub_Codigo_Ata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.XID_SUB_CODIGO_ATA.Trim();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Componente_Parte_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.ID_COMPONENTE_PARTE_IDS;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_COMPONENTE_FALLA_IDS.FEC_REG;                    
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

    }
}
