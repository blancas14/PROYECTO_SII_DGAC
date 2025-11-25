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
    public class T_GENM_AERONAVE_IDS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_aeronave_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_aeronave_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Registro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_T_GENM_AERONAVE_IDS.FECH_REGISTRO);
                    cmd.Parameters.Add("In_Hora_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.HORA_REGISTRO;
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.NUMERO_VUELO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Origen_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.XID_ORIGEN_IDS == null ? o_T_GENM_AERONAVE_IDS.XID_ORIGEN_IDS : CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_ORIGEN_IDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Destino_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.XID_DESTINO_IDS == null ? o_T_GENM_AERONAVE_IDS.XID_DESTINO_IDS : CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_DESTINO_IDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Fabricante_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Modelo_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_MODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSN_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSN_CICLO);
                    cmd.Parameters.Add("In_TSLMC_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSLMC_HORA);
                    cmd.Parameters.Add("In_TSLMC_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSLMC_MINUTO);
                    cmd.Parameters.Add("In_TSLMC_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSLMC_CICLO);
                    cmd.Parameters.Add("In_Id_Funcionamiento_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_FUNCIONAMIENTO_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_AERONAVE_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_TIPO_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_IDS", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[22].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Id_Aeronave_IDS", cmd.Parameters[24].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_update_aeronave_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_aeronave_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Registro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_T_GENM_AERONAVE_IDS.FECH_REGISTRO);
                    cmd.Parameters.Add("In_Hora_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.HORA_REGISTRO;
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.NUMERO_VUELO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Origen_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.XID_ORIGEN_IDS == null ? o_T_GENM_AERONAVE_IDS.XID_ORIGEN_IDS : CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_ORIGEN_IDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Destino_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.XID_DESTINO_IDS == null ? o_T_GENM_AERONAVE_IDS.XID_DESTINO_IDS : CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_DESTINO_IDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Fabricante_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Modelo_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_MODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSN_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSN_CICLO);
                    cmd.Parameters.Add("In_TSLMC_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSLMC_HORA);
                    cmd.Parameters.Add("In_TSLMC_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSLMC_MINUTO);
                    cmd.Parameters.Add("In_TSLMC_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_AERONAVE_IDS.TSLMC_CICLO);
                    cmd.Parameters.Add("In_Id_Funcionamiento_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_FUNCIONAMIENTO_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_AERONAVE_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_TIPO_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GENM_AERONAVE_IDS> prd_pagina_aeronave_IDS(string objPersonaJuridica, string objMatricula, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_pagina_aeronave_IDS", cn))
                {
                    string Var_Id_Persona_Juridica = objPersonaJuridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objPersonaJuridica.ToString().Trim(), VariablesWeb.AuthKey);
                    string Var_Matricula = objMatricula.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objMatricula.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Var_Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Var_Matricula;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_IDS> l_GENM_AERONAVE_IDS = new List<T_GENM_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();
                        o_T_GENM_AERONAVE_IDS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        l_GENM_AERONAVE_IDS.Add(o_T_GENM_AERONAVE_IDS);
                    }

                    cn.Close();
                    return l_GENM_AERONAVE_IDS;
                }
            }
        }

        public List<T_GENM_AERONAVE_IDS> prd_lista_matricula_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_lista_matricula_ids", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_IDS> l_GENM_AERONAVE_IDS = new List<T_GENM_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();
                        o_T_GENM_AERONAVE_IDS.XMATRICULA = CShrapEncryption.EncryptString(dr["MATRICULA"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_T_GENM_AERONAVE_IDS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        l_GENM_AERONAVE_IDS.Add(o_T_GENM_AERONAVE_IDS);
                    }

                    cn.Close();
                    return l_GENM_AERONAVE_IDS;
                }
            }
        }

        public List<T_GENM_AERONAVE_IDS> prd_pagina_det_aeronave_IDS(string objMatricula)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_pagina_det_aeronave_IDS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = objMatricula.Trim();
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_IDS> l_GENM_AERONAVE_IDS = new List<T_GENM_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();
                        o_T_GENM_AERONAVE_IDS.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString(),VariablesWeb.AuthKey);
                        o_T_GENM_AERONAVE_IDS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_GENM_AERONAVE_IDS.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_T_GENM_AERONAVE_IDS.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_GENM_AERONAVE_IDS.XFECHA_REGISTRO = dr["XFECHA_REGISTRO"].ToString().Trim();
                        o_T_GENM_AERONAVE_IDS.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString().Trim();
                        o_T_GENM_AERONAVE_IDS.NUMERO_EXPEDIENTE = dr["NUMERO_EXPEDIENTE"].ToString().Trim();
                        l_GENM_AERONAVE_IDS.Add(o_T_GENM_AERONAVE_IDS);
                    }

                    cn.Close();
                    return l_GENM_AERONAVE_IDS;
                }
            }
        }

        public T_GENM_AERONAVE_IDS prd_select_aeronave_ids(T_GENM_AERONAVE_IDS o_T_Genm_Aeronave_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_select_aeronave_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Aeronave_IDS.XID_AERONAVE_IDS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aeronave_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ac_Correctiva_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ac_Preventiva_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_IDS> l_Genm_Aeronave_IDS = new List<T_GENM_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Aeronave_IDS.T_GENM_SUCESO_AERONAVE_IDS = new T_GENM_SUCESO_AERONAVE_IDS();
                    o_T_Genm_Aeronave_IDS.T_GENM_ACCION_CORRECTIVA_IDS = new T_GENM_ACCION_CORRECTIVA_IDS();
                    o_T_Genm_Aeronave_IDS.T_GENM_ACCION_PREVENTIVA_IDS = new T_GENM_ACCION_PREVENTIVA_IDS();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        o_T_Genm_Aeronave_IDS.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.MATRICULA = dr["MATRICULA"].ToString();
                        o_T_Genm_Aeronave_IDS.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_T_Genm_Aeronave_IDS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.FECH_REGISTRO = DataUtil.StrToDateDMY(dr["FECHA_REGISTRO"]);
                        o_T_Genm_Aeronave_IDS.HORA_REGISTRO = dr["HORA_REGISTRO"].ToString();
                        o_T_Genm_Aeronave_IDS.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString();
                        o_T_Genm_Aeronave_IDS.XID_ORIGEN_IDS = CShrapEncryption.EncryptString(dr["ID_ORIGEN_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.XID_DESTINO_IDS = CShrapEncryption.EncryptString(dr["ID_DESTINO_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.XID_FUNCIONAMIENTO_IDS = CShrapEncryption.EncryptString(dr["ID_FUNCIONAMIENTO_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.XID_SITUACION_IDS = CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_IDS.TSN_HORA = Convert.ToInt32(dr["TSN_HORA"].ToString());
                        o_T_Genm_Aeronave_IDS.TSN_MINUTO = Convert.ToInt32(dr["TSN_MINUTO"].ToString());
                        o_T_Genm_Aeronave_IDS.TSLMC_HORA = Convert.ToInt32(dr["TSLMC_HORA"].ToString());
                        o_T_Genm_Aeronave_IDS.TSLMC_CICLO = Convert.ToInt32(dr["TSLMC_CICLO"].ToString());
                        o_T_Genm_Aeronave_IDS.TSN_CICLO = Convert.ToInt32(dr["TSN_CICLO"].ToString());
                        o_T_Genm_Aeronave_IDS.TSLMC_MINUTO = Convert.ToInt32(dr["TSLMC_MINUTO"].ToString());
                        o_T_Genm_Aeronave_IDS.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        
                    }

                    //DATOS SUCESO
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_SUCESO_AERONAVE_IDS o_T_Genm_Suceso_IDS = new T_GENM_SUCESO_AERONAVE_IDS();
                        o_T_Genm_Suceso_IDS.XID_SUCESO_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_SUCESO_AERONAVE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Suceso_IDS.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Suceso_IDS.XID_CAUSA_FALLO_IDS = CShrapEncryption.EncryptString(dr["ID_CAUSA_FALLO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Suceso_IDS.OBS_SUCESO_1 = DataUtil.NullString(dr["OBS_SUCESO_1"]).ToString().Trim();
                        o_T_Genm_Aeronave_IDS.T_GENM_SUCESO_AERONAVE_IDS = o_T_Genm_Suceso_IDS;

                    }

                    //DATOS ACCION CORRECTIVA
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_ACCION_CORRECTIVA_IDS o_T_Genm_Accion_Correctiva_IDS = new T_GENM_ACCION_CORRECTIVA_IDS();
                        o_T_Genm_Accion_Correctiva_IDS.XID_ACCION_CORRECTIVA_IDS = CShrapEncryption.EncryptString(dr["ID_ACCION_CORRECTIVA_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Correctiva_IDS.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Correctiva_IDS.XID_CARGO_IDS = CShrapEncryption.EncryptString(dr["ID_CARGO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Correctiva_IDS.NOMBRE = DataUtil.NullString(dr["NOMBRE"]).ToString().Trim();
                        o_T_Genm_Accion_Correctiva_IDS.NRO_LICENCIA = DataUtil.NullString(dr["NRO_LICENCIA"]).ToString().Trim();
                        o_T_Genm_Accion_Correctiva_IDS.CERTIFICADO = DataUtil.NullString(dr["CERTIFICADO"]).ToString().Trim();
                        o_T_Genm_Accion_Correctiva_IDS.DOCUMENTO_REFERENCIA = DataUtil.NullString(dr["DOCUMENTO_REFERENCIA"]).ToString().Trim();
                        o_T_Genm_Accion_Correctiva_IDS.XID_SITUACION_IDS = CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Correctiva_IDS.OBS_CORRECTIVA_1 = DataUtil.NullString(dr["OBS_CORRECTIVA_1"]).ToString().Trim();
                        o_T_Genm_Accion_Correctiva_IDS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + dr["NRO"].ToString().Trim();
                        o_T_Genm_Aeronave_IDS.T_GENM_ACCION_CORRECTIVA_IDS = o_T_Genm_Accion_Correctiva_IDS;
                    }

                    //DATOS ACCION PREVENTIVA
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_ACCION_PREVENTIVA_IDS o_T_Genm_Accion_Preventiva_IDS = new T_GENM_ACCION_PREVENTIVA_IDS();
                        o_T_Genm_Accion_Preventiva_IDS.XID_ACCION_PREVENTIVA_IDS = CShrapEncryption.EncryptString(dr["ID_ACCION_PREVENTIVA_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Preventiva_IDS.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Preventiva_IDS.XID_CARGO_IDS = CShrapEncryption.EncryptString(dr["ID_CARGO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Accion_Preventiva_IDS.NOMBRE = DataUtil.NullString(dr["NOMBRE"]).ToString().Trim();
                        o_T_Genm_Accion_Preventiva_IDS.NRO_LICENCIA = DataUtil.NullString(dr["NRO_LICENCIA"]).ToString().Trim();
                        o_T_Genm_Accion_Preventiva_IDS.CERTIFICADO = DataUtil.NullString(dr["CERTIFICADO"]).ToString().Trim();
                        o_T_Genm_Accion_Preventiva_IDS.OBS_PREVENTIVA_1 = DataUtil.NullString(dr["OBS_PREVENTIVA_1"]).ToString().Trim();
                        o_T_Genm_Accion_Preventiva_IDS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + dr["NRO"].ToString().Trim();
                        o_T_Genm_Aeronave_IDS.T_GENM_ACCION_PREVENTIVA_IDS = o_T_Genm_Accion_Preventiva_IDS;
                    }

                    cn.Close();

                    return o_T_Genm_Aeronave_IDS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_archivo_aero_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_archivo_aero_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.MATRICULA.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_Fecha_Registro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_T_GENM_AERONAVE_IDS.FECH_REGISTRO);
                    cmd.Parameters.Add("In_Hora_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.HORA_REGISTRO;
                    cmd.Parameters.Add("In_Id_Funcionamiento_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.ID_FUNCIONAMIENTO_IDS;
                    cmd.Parameters.Add("In_Numero_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.NUMERO_EXPEDIENTE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.FEC_REG;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_IDS", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Id_Aeronave_IDS", cmd.Parameters[9].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_update_expediente_ids(T_GENM_AERONAVE_IDS o_T_GENM_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_expediente_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_AERONAVE_IDS.XID_AERONAVE_IDS.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.NUMERO_EXPEDIENTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_AERONAVE_IDS.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public T_GENM_AERONAVE_IDS prd_get_expediente_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_get_expediente_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_IDS T_GENM_AERONAVE_IDS = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();
                        T_GENM_AERONAVE_IDS.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_GENM_AERONAVE_IDS.NUMERO_EXPEDIENTE = dr["NUMERO_EXPEDIENTE"].ToString().Trim();
                    }

                    cn.Close();
                    return T_GENM_AERONAVE_IDS;
                }
            }
        }

    }
}
