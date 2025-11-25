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
    public class T_GENM_OPERACION_VUELO_DRP_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_OPERACION_VUELO", cn))
                {
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    try
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_File_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_FILE_OPERACION, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Fec_Operacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_OPERACION;
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_ANO;
                        cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_MES;
                        
                        cmd.Parameters.Add("In_Desc_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESC_ORIGEN);
                        cmd.Parameters.Add("In_Oaci_Origem", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.OACI_ORIGEN);
                        cmd.Parameters.Add("In_Depart_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DEPART_UBI_ORIGEN);

                        cmd.Parameters.Add("In_Desc_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESC_DESTINO);
                        cmd.Parameters.Add("In_Oaci_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.OACI_DESTINO);
                        cmd.Parameters.Add("In_Depart_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DEPART_UBI_DESTINO);

                        cmd.Parameters.Add("In_Pasj_Pag_Dir", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_PAG_DIR;
                        cmd.Parameters.Add("In_Pasj_Conex", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_CONEX;
                        cmd.Parameters.Add("In_Pasj_No_Pag", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_NO_PAG;
                        cmd.Parameters.Add("In_Pasj_Transito", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_TRANSITO;
                        cmd.Parameters.Add("In_Tot_Pasj", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_PASJ;
                        cmd.Parameters.Add("In_Tot_Infan", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_INFAN;
                        cmd.Parameters.Add("In_Carga_Dir", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CARGA_DIR.ToString();
                        cmd.Parameters.Add("In_Carga_Conex", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CORREO_CONEX.ToString();
                        cmd.Parameters.Add("In_Tot_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CARGA.ToString();
                        cmd.Parameters.Add("In_Correo_Dir", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CORREO_DIR.ToString();
                        cmd.Parameters.Add("In_Correo_Conex", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CORREO_CONEX.ToString();
                        cmd.Parameters.Add("In_Tot_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CORREO.ToString();
                        cmd.Parameters.Add("In_Vuel_Reali", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.VUEL_REALI;
                        cmd.Parameters.Add("In_Distancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DISTANCIA.ToString();
                        cmd.Parameters.Add("In_Cap_Asien", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_ASIEN;
                        cmd.Parameters.Add("In_Fac_Ocu_Pasj", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAC_OCU_PASJ.ToString();
                        cmd.Parameters.Add("In_Cap_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_CARGA.ToString();
                        cmd.Parameters.Add("In_Fac_Ocu_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAC_OCU_CARGA.ToString();
                        cmd.Parameters.Add("In_Num_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.NUM_VUELO;
                        cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MATRICULA;
                        cmd.Parameters.Add("In_Fab_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAB_AERONAVE;
                        cmd.Parameters.Add("In_Mod_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MOD_AERONAVE;
                        cmd.Parameters.Add("In_Estado", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ESTADO;
                        cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OBSERVACION;
                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OPERACION_VUELO_DRP.FLG_ESTADO).ToString();
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_REG;

                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.CONTENINTE);
                        cmd.Parameters.Add("In_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.PAIS);
                        cmd.Parameters.Add("In_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.ORIGEN);
                        cmd.Parameters.Add("In_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESTINO);

                        cmd.Parameters.Add("In_Designador_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESIGNADOR_OACI);
                        cmd.Parameters.Add("In_Peso_Max", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PESO_MAXIMO.ToString();

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[38].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[39].Value.ToString().Trim());
                    }
                    catch (Exception ex)
                    {
                        result.Add("flag", false);
                        result.Add("message", ex.Message.ToString());
                    }

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO_NO_REG(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_OPER_VUELO_NO_REG", cn))
                {
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    try
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_File_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_FILE_OPERACION, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Fec_Operacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_OPERACION;
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_ANO;
                        cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_MES;

                        cmd.Parameters.Add("In_Desc_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DESC_ORIGEN;
                        cmd.Parameters.Add("In_Oaci_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OACI_ORIGEN;
                        cmd.Parameters.Add("In_Depart_Ubi_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DEPART_UBI_ORIGEN;
                        
                        cmd.Parameters.Add("In_Desc_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DESC_DESTINO;
                        cmd.Parameters.Add("In_Oaci_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OACI_DESTINO;
                        cmd.Parameters.Add("In_Depart_Ubi_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DEPART_UBI_DESTINO;

                        cmd.Parameters.Add("In_Pasj_Pag_Dir", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_PAG_DIR;
                        cmd.Parameters.Add("In_Pasj_Conex", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_CONEX;
                        cmd.Parameters.Add("In_Pasj_No_Pag", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_NO_PAG;
                        cmd.Parameters.Add("In_Pasj_Transito", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PASJ_TRANSITO;
                        cmd.Parameters.Add("In_Tot_Pasj", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_PASJ;
                        cmd.Parameters.Add("In_Tot_Infan", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_INFAN;
                        cmd.Parameters.Add("In_Carga_Dir", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CARGA_DIR.ToString();
                        cmd.Parameters.Add("In_Carga_Conex", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CORREO_CONEX.ToString();
                        cmd.Parameters.Add("In_Tot_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CARGA.ToString();
                        cmd.Parameters.Add("In_Correo_Dir", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CORREO_DIR.ToString();
                        cmd.Parameters.Add("In_Correo_Conex", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CORREO_CONEX.ToString();
                        cmd.Parameters.Add("In_Tot_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CORREO.ToString();
                        cmd.Parameters.Add("In_Vuel_Reali", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.VUEL_REALI;
                        cmd.Parameters.Add("In_Distancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DISTANCIA.ToString();
                        cmd.Parameters.Add("In_Cap_Asien", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_ASIEN;
                        cmd.Parameters.Add("In_Fac_Ocu_Pasj", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAC_OCU_PASJ.ToString();
                        cmd.Parameters.Add("In_Cap_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_CARGA.ToString();
                        cmd.Parameters.Add("In_Fac_Ocu_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAC_OCU_CARGA.ToString();
                        cmd.Parameters.Add("In_Num_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.NUM_VUELO;
                        cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MATRICULA;
                        cmd.Parameters.Add("In_Fab_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAB_AERONAVE;
                        cmd.Parameters.Add("In_Mod_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MOD_AERONAVE;
                        cmd.Parameters.Add("In_Estado", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ESTADO;
                        cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OBSERVACION;
                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OPERACION_VUELO_DRP.FLG_ESTADO).ToString();
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_REG;

                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cmd.Parameters.Add("In_Designador_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESIGNADOR_OACI);
                        cmd.Parameters.Add("In_Peso_Max", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PESO_MAXIMO.ToString();

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[38].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[39].Value.ToString().Trim());
                    }
                    catch (Exception ex)
                    {
                        result.Add("flag", false);
                        result.Add("message", ex.Message.ToString());
                    }

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO_TURISTICO(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_OPER_VUELO_TUR", cn))
                {
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    try
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_File_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_FILE_OPERACION, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Fec_Operacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_OPERACION;
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_ANO;
                        cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_MES;
                        cmd.Parameters.Add("In_Desc_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_OPERACION_VUELO_DRP.DESC_ORIGEN);
                        cmd.Parameters.Add("In_Oaci_Origem", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OACI_ORIGEN.ToUpper();
                        cmd.Parameters.Add("In_Desc_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_OPERACION_VUELO_DRP.DESC_DESTINO);
                        cmd.Parameters.Add("In_Oaci_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OACI_DESTINO.ToUpper();
                        cmd.Parameters.Add("In_Tot_Pasj", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_PASJ;
                        cmd.Parameters.Add("In_Tot_Infan", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_INFAN;
                        cmd.Parameters.Add("In_Tot_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CARGA.ToString();
                        cmd.Parameters.Add("In_Tot_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CORREO.ToString();
                        cmd.Parameters.Add("In_Vuel_Reali", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.VUEL_REALI;
                        cmd.Parameters.Add("In_Distancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DISTANCIA.ToString();
                        cmd.Parameters.Add("In_Cap_Asien", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_ASIEN;
                        cmd.Parameters.Add("In_Fac_Ocu_Pasj", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAC_OCU_PASJ.ToString();
                        cmd.Parameters.Add("In_Cap_Carga", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_CARGA.ToString();
                        cmd.Parameters.Add("In_Num_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.NUM_VUELO;
                        cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MATRICULA;
                        cmd.Parameters.Add("In_Fab_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAB_AERONAVE;
                        cmd.Parameters.Add("In_Mod_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MOD_AERONAVE;
                        cmd.Parameters.Add("In_Estado", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ESTADO;
                        cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OBSERVACION;
                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OPERACION_VUELO_DRP.FLG_ESTADO).ToString();
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_REG;

                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cmd.Parameters.Add("In_Designador_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESIGNADOR_OACI);
                        cmd.Parameters.Add("In_Peso_Max", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PESO_MAXIMO.ToString();


                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[27].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[28].Value.ToString().Trim());
                    }
                    catch (Exception ex)
                    {
                        result.Add("flag", false);
                        result.Add("message", ex.Message.ToString());
                    }
                    
                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_OPERACION_VUELO_HELICOPTERO(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_OPER_VUELO_HEL", cn))
                {
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    try
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_File_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_OPERACION_VUELO_DRP.XID_FILE_OPERACION, VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Fec_Operacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_OPERACION;
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_ANO;
                        cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_MES;
                        cmd.Parameters.Add("In_Tipo_Serv", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TIPO_SERVICIO;
                        cmd.Parameters.Add("In_Fab_Mod_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FAB_MOD_AERONAVE;
                        cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MATRICULA;
                        cmd.Parameters.Add("In_Desc_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DESC_ORIGEN;
                        cmd.Parameters.Add("In_Depart_Ubi_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DEPART_UBI_ORIGEN;
                        cmd.Parameters.Add("In_Desc_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DESC_DESTINO;
                        cmd.Parameters.Add("In_Depart_Ubi_Destino", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DEPART_UBI_DESTINO;
                        cmd.Parameters.Add("In_Tot_Pasj", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_PASJ;
                        cmd.Parameters.Add("In_Carga_Int", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CARGA_INTERNA.ToString();
                        cmd.Parameters.Add("In_Carga_Ext", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CARGA_EXTERNA.ToString();
                        cmd.Parameters.Add("In_Tot_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.TOT_CORREO.ToString();
                        cmd.Parameters.Add("In_Movimiento", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.MOVIMIENTO;
                        cmd.Parameters.Add("In_Distancia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.DISTANCIA.ToString();
                        cmd.Parameters.Add("In_Cap_Asien", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_ASIEN;
                        cmd.Parameters.Add("In_Cap_Bodega", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.CAP_BODEGA.ToString();
                        cmd.Parameters.Add("In_Estado", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ESTADO;
                        cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.OBSERVACION;
                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OPERACION_VUELO_DRP.FLG_ESTADO).ToString();
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.FEC_REG;

                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cmd.Parameters.Add("In_Designador_OACI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERACION_VUELO_DRP.DESIGNADOR_OACI);
                        cmd.Parameters.Add("In_Peso_Max", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERACION_VUELO_DRP.PESO_MAXIMO.ToString();

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[25].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[26].Value.ToString().Trim());
                    }
                    catch (Exception ex)
                    {
                        result.Add("flag", false);
                        result.Add("message", ex.Message.ToString());
                    }
                    
                    return result;

                }
            }
        }

        public T_GENM_OPERACION_VUELO_DRP PRD_MSELECT_HISTORIAL_CARGA()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_HISTORIAL_CARGA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Reporte", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OPERACION_VUELO_DRP objResult = new T_GENM_OPERACION_VUELO_DRP();

                    objResult.l_MAE_ANO = new List<T_MAE_ANO>();
                    objResult.l_MAE_MES = new List<T_MAE_MES>();
                    objResult.l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    objResult.l_MAE_FORMATO_OPERACION = new List<T_MAE_FORMATO_OPERACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_PersonaJuridida = new T_GENM_PERSONA_JURIDICA();
                        o_PersonaJuridida.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_PersonaJuridida.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        objResult.l_GENM_PERSONA_JURIDICA.Add(o_PersonaJuridida);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_FORMATO_OPERACION o_FormatoReporte = new T_MAE_FORMATO_OPERACION();
                        o_FormatoReporte.XID_FORMATO_OPERACION = CShrapEncryption.EncryptString(dr["ID_FORMATO_OPERACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_FormatoReporte.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        objResult.l_MAE_FORMATO_OPERACION.Add(o_FormatoReporte);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ANO o_Anio = new T_MAE_ANO();
                        o_Anio.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Anio.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        objResult.l_MAE_ANO.Add(o_Anio);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.XMES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Mes.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        objResult.l_MAE_MES.Add(o_Mes);
                    }

                    return objResult;

                }
            }
        }


        public List<T_GENM_OPERACION_VUELO_DRP> PRD_PAGINA_HISTORIAL_CARGA(string XPERSONA_JURIDICA, string XID_TIPO_FORMATO, string XANO , string XMES, int Num_Pag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_PAGINA_HISTORIAL_CARGA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_TipoFormato", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_FORMATO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XMES, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Historial", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Num_Pag", OracleDbType.Int32, ParameterDirection.Input).Value = Num_Pag;
                    cmd.Parameters.Add("In_Cant_Reg_Pag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Total_Reg", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OPERACION_VUELO_DRP> l_GENM_OPERACION_VUELO_DRP = new List<T_GENM_OPERACION_VUELO_DRP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OPERACION_VUELO_DRP o_T_GENM_OPERACION_VUELO_DRP = new T_GENM_OPERACION_VUELO_DRP();
                        o_T_GENM_OPERACION_VUELO_DRP.XID_FILE_OPERACION = CShrapEncryption.EncryptString(dr["ID_FILE_OPERACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_OPERACION_VUELO_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_GENM_OPERACION_VUELO_DRP.RAZON_SOCIAL = DataUtil.NullString(dr["RAZON_SOCIAL"]);
                        o_T_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION = DataUtil.ObjectToInt32(dr["ID_FORMATO_OPERACION"]);
                        o_T_GENM_OPERACION_VUELO_DRP.DESC_FORMATO = o_T_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION.ToString() + ".- " +DataUtil.NullString(dr["DESC_FORMATO"]);
                        o_T_GENM_OPERACION_VUELO_DRP.DESC_FECHA_OPERACION = DataUtil.NullString(dr["DESC_ANIO"]) + "-" + DataUtil.NullString(dr["DESC_MES"]);
                        o_T_GENM_OPERACION_VUELO_DRP.LOGIN = DataUtil.NullString(dr["LOGIN"]);
                        o_T_GENM_OPERACION_VUELO_DRP.STR_FEC_REG = DataUtil.NullString(dr["FEC_REG"]);
                        o_T_GENM_OPERACION_VUELO_DRP.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_OPERACION_VUELO_DRP.TOT_REG = DataUtil.ObjectToInt32(dr["NRO_REG"]);
                        o_T_GENM_OPERACION_VUELO_DRP.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        l_GENM_OPERACION_VUELO_DRP.Add(o_T_GENM_OPERACION_VUELO_DRP);
                    }

                    cn.Close();
                    return l_GENM_OPERACION_VUELO_DRP;
                }
            }
        }


        public Dictionary<string, object> PRD_REMOVE_OPERACION_DRP(T_GENM_FILE_OPERA_VUELO_DRP o_TGENM_FILE_OPERA_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_REMOVE_OPERACION_DRP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_File_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32( CShrapEncryption.DecryptString(o_TGENM_FILE_OPERA_VUELO_DRP.XID_FILE_OPERACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FILE_OPERA_VUELO_DRP.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FILE_OPERA_VUELO_DRP.FEC_ACT;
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

        public Dictionary<string, object> PRD_VALID_CARGA_OPERACION(T_GENM_OPERACION_VUELO_DRP o_TGENM_OPERACION_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_VALID_CARGA_OPERACION", cn))
                {
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    try
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Operador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_OPERACION_VUELO_DRP.ID_PERSONA_JURIDICA) ;
                        cmd.Parameters.Add("In_Id_Tipo_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION);
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_OPERACION_VUELO_DRP.ID_ANO);
                        cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_OPERACION_VUELO_DRP.ID_MES);

                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());
                    }
                    catch (Exception ex)
                    {
                        result.Add("flag", false);
                        result.Add("message", ex.Message.ToString());
                    }

                    return result;

                }
            }
        }

    }
}
