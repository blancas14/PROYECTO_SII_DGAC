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
    public class T_GENM_BANDEJA_INTER_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_paso_uno_bandeja(T_GENM_BANDEJA_INTER_PA o_T_Genm_Bandeja_Inter_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_bandeja_inter_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Bandeja_Inter_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.FEC_ACT;
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja_Inter_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_IdEstadoBandejaInterPA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja_Inter_PA.XESTADO_BANDEJA_INTER_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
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

        public Dictionary<string, object> prd_actualiza_bandeja_inter_pa(T_GENM_BANDEJA_INTER_PA o_T_Genm_Bandeja_Inter_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_bandeja_inter_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Bandeja_Inter_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.FEC_ACT;
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja_Inter_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_IdEstadoBandejaInterPA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja_Inter_PA.XESTADO_BANDEJA_INTER_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_IdBandejaInterPA", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.OBSERVACION;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_juridica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_per_juridica", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_BANDEJAEMPRESA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_BANDEJAEMPRESA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        public T_GENM_BANDEJA_INTER_PA prd_sel_bande_inter_aero_pa(string XIDAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_bande_inter_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XIDAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_BandejaInter", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_BANDEJA_INTER_PA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA_INTER_PA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA_INTER_PA = CShrapEncryption.EncryptString(dr["ID_BANDEJA_INTER_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XESTADO_BANDEJA_INTER_PA = dr["ID_ESTADO_BANDEJA_INTER_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.ESTADO_BANDEJA = dr["ESTADO_BANDEJA"].ToString().Trim();
                    }

                    cn.Close();
                    return o_TGENM_BANDEJAEMPRESA;
                }
            }
        }
        
        public Dictionary<string, object> prd_act_sol_aer_int_pa(T_GENM_AERONAVE_PA o_T_Genm_Bandeja_Inter_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_act_sol_aer_int_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Bandeja_Inter_PA.FEC_ACT;
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja_Inter_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_IdSolicitudAeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Bandeja_Inter_PA.XSOLICITUD_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_BANDEJA_INTER_PA> prd_sel_emp_inter_bandeja(string In_Razonsocial = "", string In_Matricula = "", string In_TipoAeronave = "", string In_EstadoBandeja = "", int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_emp_inter_bandeja", cn))
                {
                    In_Matricula = In_Matricula.Equals(string.Empty) == true ? "0" : In_Matricula;
                    In_Razonsocial = In_Razonsocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToString(In_Razonsocial).ToString().Trim(), VariablesWeb.AuthKey);
                    In_TipoAeronave = In_TipoAeronave.Trim().Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(In_TipoAeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    In_EstadoBandeja = In_EstadoBandeja.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(In_EstadoBandeja.ToString().Trim(), VariablesWeb.AuthKey);


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Int32, ParameterDirection.Input).Value = In_Razonsocial;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Matricula.ToUpper();
                    cmd.Parameters.Add("In_EstadoBandeja", OracleDbType.Int32, ParameterDirection.Input).Value = In_EstadoBandeja;
                    cmd.Parameters.Add("Out_Cur_BandejaInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_TipoAeronave", OracleDbType.Int32, ParameterDirection.Input).Value = In_TipoAeronave;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA_INTER_PA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA_INTER_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA_INTER_PA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA_INTER_PA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA_INTER_PA = CShrapEncryption.EncryptString(dr["ID_BANDEJA_INTER_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.ESTADO_BANDEJA = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_BANDEJA_INTER_PA = dr["ID_ESTADO_BANDEJA_INTER_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.DESCRIPCION_TIPO_AERONAVE = dr["DESCRIPCION_TIPO_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.DESCRIPCION_SOLICITUD = dr["DESCRIPCION_SOLICITUD"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }
    }
}
