using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_GENM_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_aeronave_pa(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_aeronave_pa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Numeroserie", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_AERONAVEPA.NUMERO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Fechafabricacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FECHA_FABRICACION;
                    cmd.Parameters.Add("In_Horasaeronave", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.HORAS_AERONAVE;
                    cmd.Parameters.Add("In_Ciclosaeroanve", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CICLOS_AERONAVE;
                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XFABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XMODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_ESTADO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Fechainscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.XFECHA_INSCRIPCION);
                    cmd.Parameters.Add("In_Idtipoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XTIPO_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idtipoasignacionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Solicitudaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XSOLICITUD_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fechainformacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FECHA_INFORMACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_AERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IDAERONAVEPA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_HorasVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.HORAS_VUELO);
                    cmd.Parameters.Add("In_MinutosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.MINUTOS_VUELO);
                    cmd.Parameters.Add("In_CiclosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.CICLOS_VUELO);
                    cmd.Parameters.Add("In_FechaTurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.XFECHA_TURNM);
                    cmd.Parameters.Add("In_TboHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TBO_HORA;
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TBO_MINUTO;
                    cmd.Parameters.Add("In_TsoHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TSO_HORA;
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TSO_MINUTO;
                    cmd.Parameters.Add("In_RemanenteTohHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.REMANENTE_TOH_HORA;
                    cmd.Parameters.Add("In_RemanenteTohMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.REMANENTE_TOH_MINUTO;
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.XFECHA_CURM);
                    cmd.Parameters.Add("In_CboHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CBO_HORA;
                    cmd.Parameters.Add("In_CsoHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CSO_HORA;
                    cmd.Parameters.Add("In_RemanenteCohHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.REMANENTE_COH_HORA;

                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XID_PAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.XID_AERODROMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XID_AERODROMO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[20].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_aeronave_pa_i(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_aeronave_pa_i", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Numeroserie", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.NUMERO_SERIE;
                    cmd.Parameters.Add("In_Fechafabricacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.VIGENCIA_MATRICULA;
                    cmd.Parameters.Add("In_Horasaeronave", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.HORAS_AERONAVE;
                    cmd.Parameters.Add("In_Ciclosaeroanve", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CICLOS_AERONAVE;
                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XFABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XMODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_ESTADO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Fechainscripcion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FECHA_INSCRIPCION;
                    cmd.Parameters.Add("In_Idtipoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XTIPO_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idtipoasignacionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Solicitudaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XSOLICITUD_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fechainformacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.VIGENCIA_CERTI_AERONAV;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_AERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IDAERONAVEPA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_HorasVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.HORAS_VUELO);
                    cmd.Parameters.Add("In_MinutosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.MINUTOS_VUELO);
                    cmd.Parameters.Add("In_CiclosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.CICLOS_VUELO);
                    cmd.Parameters.Add("In_Flg_Sin_Vigencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_TGENM_AERONAVEPA.FLG_SIN_VIGENCIA));
                    cmd.Parameters.Add("In_Flg_Sin_Vigencia_Aero", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_TGENM_AERONAVEPA.FLG_SIN_VIGENCIA_AERONAVE));                  

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[20].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_aeronave_pa(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_aeronave_pa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Numeroserie", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_AERONAVEPA.NUMERO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Fechafabricacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FECHA_FABRICACION;
                    cmd.Parameters.Add("In_Horasaeronave", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.HORAS_AERONAVE;
                    cmd.Parameters.Add("In_Ciclosaeroanve", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CICLOS_AERONAVE;
                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XFABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XMODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_ESTADO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Fechainscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.XFECHA_INSCRIPCION);
                    cmd.Parameters.Add("In_Idtipoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XTIPO_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idtipoasignacionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Solicitudaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XSOLICITUD_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fechainformacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FECHA_INFORMACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_AERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_HorasVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.HORAS_VUELO);
                    cmd.Parameters.Add("In_MinutosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.MINUTOS_VUELO);
                    cmd.Parameters.Add("In_CiclosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.CICLOS_VUELO);
                    cmd.Parameters.Add("In_VigenciaMatricula", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.VIGENCIA_MATRICULA);
                    cmd.Parameters.Add("In_VigenciaCertiAeronav", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.VIGENCIA_CERTI_AERONAV);
                    cmd.Parameters.Add("In_FechaTurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.XFECHA_TURNM);
                    cmd.Parameters.Add("In_TboHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TBO_HORA;
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TBO_MINUTO;
                    cmd.Parameters.Add("In_TsoHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TSO_HORA;
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.TSO_MINUTO;
                    cmd.Parameters.Add("In_RemanenteTohHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.REMANENTE_TOH_HORA;
                    cmd.Parameters.Add("In_RemanenteTohMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.REMANENTE_TOH_MINUTO;
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_AERONAVEPA.XFECHA_CURM); 
                    cmd.Parameters.Add("In_CboHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CBO_HORA;
                    cmd.Parameters.Add("In_CsoHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.CSO_HORA;
                    cmd.Parameters.Add("In_RemanenteCohHora", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.REMANENTE_COH_HORA;

                    cmd.Parameters.Add("In_Flg_Sin_Vigencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_TGENM_AERONAVEPA.FLG_SIN_VIGENCIA));
                    cmd.Parameters.Add("In_Flg_Sin_Vigencia_Aero", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_TGENM_AERONAVEPA.FLG_SIN_VIGENCIA_AERONAVE));

                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XID_PAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.XID_AERODROMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XID_AERODROMO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());
                    return result;

                }
            }
        }
        public T_GENM_AERONAVE_PA prd_select_registro_aero_pa(T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_registro_aero_pa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Aeronave_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PerNatSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PerJurSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_ContactoSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_DatosTec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tanques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Avionica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Operacionales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_DeclaConformidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cambio_Propietario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Aeronave_PA.datosSolicitante = new T_GENM_SOLICITANTE_PA();
                    o_T_Genm_Aeronave_PA.listaMotores = new List<T_GENM_MOTOR_AERONAVE_PA>();
                    o_T_Genm_Aeronave_PA.listaHelices = new List<T_GENM_HELICES_PA>();
                    o_T_Genm_Aeronave_PA.listaTrenes = new List<T_GENM_TRENES_PA>();
                    o_T_Genm_Aeronave_PA.listaHelicoptero = new List<T_GENM_HELICOPTERO_PA>();
                    o_T_Genm_Aeronave_PA.datosTecnicos = new T_GENM_DATOS_TEC_AERONAVE_PA();
                    o_T_Genm_Aeronave_PA.datosTanques = new T_GENM_TANQUES_PA();
                    o_T_Genm_Aeronave_PA.datoAvionica = new T_GENM_EQUIPO_AVIONICA_PA();
                    o_T_Genm_Aeronave_PA.datoOperaciones = new T_GENM_DATOS_OPERACIONALES_PA();
                    o_T_Genm_Aeronave_PA.listaDeclaracionConformidad = new List<T_GEND_ITEM_CONFORMIDAD_PA>();

                    o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante = new T_GENM_PERSONA_NATURAL();
                    o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Aeronave_PA.datosSolicitante.ContactoRepre = new T_GENM_CONTACTO();
                    o_T_Genm_Aeronave_PA.datosSolicitante.CambioPropietario = new T_GENM_CAMBIO_PROPIETARIO_PA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Aeronave_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.FECHA_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]);
                        o_T_Genm_Aeronave_PA.HORAS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["HORAS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.MINUTOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTOS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.CICLOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CICLOS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XESTADO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.FECHA_INSCRIPCION = Convert.ToDateTime(dr["FECHA_INSCRIPCION"]);
                        o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XSOLICITUD_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.FECHA_INFORMACION = Convert.ToDateTime(dr["FECHA_INFORMACION"]);
                        o_T_Genm_Aeronave_PA.FECHA_TURNM = DataUtil.ObjectToDateTime(dr["FECHA_TURNM"]);
                        o_T_Genm_Aeronave_PA.TBO_HORA = DataUtil.ObjectToInt32(dr["TBO_HORA"]);
                        o_T_Genm_Aeronave_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"]);
                        o_T_Genm_Aeronave_PA.TSO_HORA = DataUtil.ObjectToInt32(dr["TSO_HORA"]);
                        o_T_Genm_Aeronave_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"]);
                        o_T_Genm_Aeronave_PA.REMANENTE_TOH_HORA = DataUtil.ObjectToInt32(dr["REMANENTE_TOH_HORA"]);
                        o_T_Genm_Aeronave_PA.REMANENTE_TOH_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_TOH_MINUTO"]);
                        o_T_Genm_Aeronave_PA.FECHA_CURM = DataUtil.ObjectToDateTime(dr["FECHA_CURM"]);
                        o_T_Genm_Aeronave_PA.CBO_HORA = DataUtil.ObjectToInt32(dr["CBO_HORA"]);
                        o_T_Genm_Aeronave_PA.CSO_HORA = DataUtil.ObjectToInt32(dr["CSO_HORA"]);
                        o_T_Genm_Aeronave_PA.REMANENTE_COH_HORA = DataUtil.ObjectToInt32(dr["REMANENTE_COH_HORA"]);

                        o_T_Genm_Aeronave_PA.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    //datos aeronave
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_SOLICITANTE_PA o_T_Genm_Solicitante = new T_GENM_SOLICITANTE_PA();
                        o_T_Genm_Solicitante.XSOLICITANTE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XPERSONA_NATURAL_REPRE = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL_REPRE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XCONDICION_SOLIC_PA = CShrapEncryption.EncryptString(dr["ID_CONDICION_SOLIC_PA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_T_Genm_Aeronave_PA.datosSolicitante = o_T_Genm_Solicitante;
                    }


                    //datos solicitante
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_T_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();

                        o_T_Genm_Persona_Natural.NUMERO_DOCUMENTO = DataUtil.NullString(dr["NUMERO_DOCUMENTO"]).ToString().Trim();
                        o_T_Genm_Persona_Natural.NOMBRE_COMPLETO = dr["APELLIDO_PATERNO"].ToString().Trim() + " " + dr["APELLIDO_MATERNO"].ToString().Trim() + " " + dr["NOMBRES"].ToString().Trim();
                        o_T_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante = o_T_Genm_Persona_Natural;
                    }
                    //datos solicitante natural
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        o_T_Genm_Persona_Juridica.RUC = dr["RUC"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.DIRECCION_COMPLETA = dr["DIRECCION"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = o_T_Genm_Persona_Juridica;
                    }
                    //datos solicitante contacto
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_CONTACTO o_T_Genm_Contacto = new T_GENM_CONTACTO();
                        o_T_Genm_Contacto.CARGO_DESCRIPCION = dr["DESCRIPCION_CARGO"].ToString().Trim();
                        o_T_Genm_Contacto.NOMBRE_COMPLETO = dr["APELLIDO_PATERNO"].ToString().Trim() + " " + dr["APELLIDO_MATERNO"].ToString().Trim() + " " + dr["NOMBRES"].ToString().Trim();
                        o_T_Genm_Contacto.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        o_T_Genm_Contacto.CORREO = dr["CORREO"].ToString().Trim();
                        o_T_Genm_Contacto.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.ContactoRepre = o_T_Genm_Contacto;
                    }
                    //datos tecnicos
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DATOS_TEC_AERONAVE_PA o_T_Genm_Datos_Tec_Aeronave_PA = new T_GENM_DATOS_TEC_AERONAVE_PA();
                        o_T_Genm_Datos_Tec_Aeronave_PA.XDATOS_TEC_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_DATOS_TEC_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XTIPO_SERVICIO_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XCATEGORIA_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XUTIL_AERONAVE_RAP_PA = CShrapEncryption.EncryptString(dr["ID_UTIL_AERONAVE_RAP_PA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Datos_Tec_Aeronave_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                        o_T_Genm_Datos_Tec_Aeronave_PA.PESO_MAXIMO_DECOLAJE = Convert.ToDecimal(dr["PESO_MAXIMO_DECOLAJE"].ToString().Trim());
                        o_T_Genm_Datos_Tec_Aeronave_PA.PESO_OPERACIONAL_BASICO = Convert.ToDecimal(dr["PESO_OPERACIONAL_BASICO"].ToString().Trim());
                        o_T_Genm_Datos_Tec_Aeronave_PA.PESO_MAXIMO_ATERRIZAJE = Convert.ToDecimal(dr["PESO_MAXIMO_ATERRIZAJE"].ToString().Trim());
                        o_T_Genm_Datos_Tec_Aeronave_PA.PESO_MAXIMO_TAXEO = Convert.ToDecimal(dr["PESO_MAXIMO_TAXEO"].ToString().Trim());
                        o_T_Genm_Datos_Tec_Aeronave_PA.PESO_MAXIMO_CERO_COMBUSTIBLE = Convert.ToDecimal(dr["PESO_MAXIMO_CERO_COMBUSTIBLE"].ToString().Trim());

                        o_T_Genm_Datos_Tec_Aeronave_PA.XUNIDAD_PESO_BASICO_VACIO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_PESO_BASICO_VACIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XUNIDAD_MAXIMO_DECOLAJE = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MAXIMO_DECOLAJE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XUNIDAD_PESO_OPERACIONAL_BAS = CShrapEncryption.EncryptString(dr["ID_UNIDAD_PESO_OPERACIONAL_BAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XUNIDAD_MAXIMO_ATERRIZAJE = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MAXIMO_ATERRIZAJE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XUNIDAD_PESO_MAXIMO_TAXEO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_PESO_MAXIMO_TAXEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Datos_Tec_Aeronave_PA.XUNIDAD_MAXIMO_CERO_COMBUSTI = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MAXIMO_CERO_COMBUSTI"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosTecnicos = o_T_Genm_Datos_Tec_Aeronave_PA;
                    }
                    //datos tanques
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        o_T_Genm_Aeronave_PA.datosTanques.XTANQUES_PA = CShrapEncryption.EncryptString(dr["ID_TANQUES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datosTanques.NRO_TANQUES_COMBUSTIBLE = Convert.ToInt32(dr["NRO_TANQUES_COMBUSTIBLE"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.CAPACIDAD_COMBUSTIBLE = Convert.ToDecimal(dr["CAPACIDAD_COMBUSTIBLE"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.NRO_TRIPULACION = Convert.ToInt32(dr["NRO_TRIPULACION"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.CAPACIDAD_OXIGENO_TRIPULACION = Convert.ToDecimal(dr["CAPACIDAD_OXIGENO_TRIPULACION"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.NRO_PASAJEROS = Convert.ToInt32(dr["NRO_PASAJEROS"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.CAPACIDAD_OXIGENO_PASAJEROS = Convert.ToDecimal(dr["CAPACIDAD_OXIGENO_PASAJEROS"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.XUNIDAD_MEDIDA_COMBUSTIBLE = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_COMBUSTIBLE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datosTanques.XUNIDAD_MEDIDA_CAP_OXIGENO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CAP_OXIGENO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datosTanques.XUNIDAD_MEDIDA_CAP_PASA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CAP_PASA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datosTanques.CAPACIDAD_TANQUE_UNO = Convert.ToDecimal(dr["CAPACIDAD_TANQUE_UNO"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.CAPACIDAD_TANQUE_DOS = Convert.ToDecimal(dr["CAPACIDAD_TANQUE_DOS"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datosTanques.CAPACIDAD_TANQUE_TRES = Convert.ToDecimal(dr["CAPACIDAD_TANQUE_TRES"].ToString().Trim());
                    }
                    //datos avionica
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        o_T_Genm_Aeronave_PA.datoAvionica.XEQUIPO_AVIONICA_PA = CShrapEncryption.EncryptString(dr["ID_EQUIPO_AVIONICA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoAvionica.CODIGO_ASIGNACION_DIRECCIONES = dr["CODIGO_ASIGNACION_DIRECCIONES"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.ELT_CODIFICACION = dr["ELT_CODIFICACION"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.VHF_COMUNICACION = dr["VHF_COMUNICACION"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.VHF_RANGO_FRECUENCIA_INI = dr["VHF_RANGO_FRECUENCIA_INI"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.VHF_RANGO_FRECUENCIA_FIN = dr["VHF_RANGO_FRECUENCIA_FIN"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.HF_COMUNICACION = dr["HF_COMUNICACION"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.HF_RANGO_FRECUENCIA_INI = dr["HF_RANGO_FRECUENCIA_INI"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.HF_RANGO_FRECUENCIA_FIN = dr["HF_RANGO_FRECUENCIA_FIN"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.VOR_ILS = dr["VOR_ILS"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.VOR_ILS_RANGO_FRECUENCIA_INI = dr["VOR_ILS_RANGO_FRECUENCIA_INI"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.VOR_ILS_RANGO_FRECUENCIA_FIN = dr["VOR_ILS_RANGO_FRECUENCIA_FIN"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.ADF = dr["ADF"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.ADF_RANGO_FRECUENCIA_INI = dr["ADF_RANGO_FRECUENCIA_INI"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoAvionica.ADF_RANGO_FRECUENCIA_FIN = dr["ADF_RANGO_FRECUENCIA_FIN"].ToString().Trim();

                        o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_VHF = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_VHF"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_HF = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_HF"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_VOR = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_VOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_ADF = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_ADF"].ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    //datos operacionales
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        o_T_Genm_Aeronave_PA.datoOperaciones.XDATOS_OPERACIONALES_PA = CShrapEncryption.EncryptString(dr["ID_DATOS_OPERACIONALES_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.TRIPULACION_MINIMA = dr["TRIPULACION_MINIMA"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.NRO_PASAJEROS_MAXIMO = Convert.ToInt32(dr["NRO_PASAJEROS_MAXIMO"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.datoOperaciones.CAPACIDAD_CARGA_UTIL = dr["CAPACIDAD_CARGA_UTIL"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.NRO_BODEGAS = dr["NRO_BODEGAS"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.CAPACIDAD_CARGA_BODEGAS = dr["CAPACIDAD_CARGA_BODEGAS"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.CAPACIDAD_VOLUMETRICA_BODEGAS = dr["CAPACIDAD_VOLUMETRICA_BODEGAS"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.AUTONOMIA_VUELO = dr["AUTONOMIA_VUELO"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.CONSUMO_HORARIO_COMBUSTIBLE = dr["CONSUMO_HORARIO_COMBUSTIBLE"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.TECHO_MAXIMO = dr["TECHO_MAXIMO"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.TECHO_CRUCERO = dr["TECHO_CRUCERO"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.VELOCIDAD_MAXIMA = dr["VELOCIDAD_MAXIMA"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datoOperaciones.VELOCIDAD_CRUCERO = dr["VELOCIDAD_CRUCERO"].ToString().Trim();

                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CAP_CARGA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA_BO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CAP_CARGA_BO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_VOL_BO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CAP_VOL_BO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_HORAS_VUELO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_HORAS_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CONS_COMB = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CONS_COMB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_TECHO_MAX = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_TECHO_MAX"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_TECHO_CRU = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_TECHO_CRU"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_VEL_MAX = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_VEL_MAX"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_VEL_CRU = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_VEL_CRU"].ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    //datos conformidad

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GEND_ITEM_CONFORMIDAD_PA o_ItemConformidad = new T_GEND_ITEM_CONFORMIDAD_PA();
                        o_ItemConformidad.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_ItemConformidad.XDECLACONFORMIDADPA = CShrapEncryption.EncryptString(dr["ID_DECLA_CONFORMIDAD_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ItemConformidad.XITEM_CONFORMIDAD_PA = dr["ID_ITEM_CONFORMIDAD_PA"].ToString().Trim().Equals(string.Empty) ? string.Empty : CShrapEncryption.EncryptString(dr["ID_ITEM_CONFORMIDAD_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ItemConformidad.XTIPO_LEYENDA_PA = dr["ID_TIPO_LEYENDA_PA"].ToString().Trim().Equals(string.Empty) ? string.Empty : CShrapEncryption.EncryptString(dr["ID_TIPO_LEYENDA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.listaDeclaracionConformidad.Add(o_ItemConformidad);
                    }

                    //datos SUNARP
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_GENM_CAMBIO_PROPIETARIO_PA o_T_Genm_Cambio_Propietario_PA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                        o_T_Genm_Cambio_Propietario_PA.FECHA_SUNARP = DataUtil.ObjectToDateTime(dr["FECHA_EXPEDICION"]);
                        o_T_Genm_Cambio_Propietario_PA.OBSERVACION_SUNARP = dr["OBSERVACION"].ToString().Trim();
                        o_T_Genm_Cambio_Propietario_PA.FECHA_CONTRATO = DataUtil.ObjectToDateTime(dr["FECHA_VIGENCIA"]);
                        o_T_Genm_Cambio_Propietario_PA.DES_TIPO_CAMBIO_PA = dr["DES_TIPO_CAMBIO_PA"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.datosSolicitante.CambioPropietario = o_T_Genm_Cambio_Propietario_PA;
                    }

                    cn.Close();

                    return o_T_Genm_Aeronave_PA;
                }
            }
        }

        public T_GENM_AERONAVE_PA prd_select_registro_aero_i_pa(T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_registro_aero_i_pa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Aeronave_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PerNatSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PerJurSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_ContactoSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_DatosTec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tanques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Avionica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Operacionales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_DeclaConformidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Aeronave_PA.datosSolicitante = new T_GENM_SOLICITANTE_PA();
                    o_T_Genm_Aeronave_PA.listaMotores = new List<T_GENM_MOTOR_AERONAVE_PA>();
                    o_T_Genm_Aeronave_PA.listaHelices = new List<T_GENM_HELICES_PA>();
                    o_T_Genm_Aeronave_PA.listaTrenes = new List<T_GENM_TRENES_PA>();
                    o_T_Genm_Aeronave_PA.listaHelicoptero = new List<T_GENM_HELICOPTERO_PA>();
                    o_T_Genm_Aeronave_PA.datosTecnicos = new T_GENM_DATOS_TEC_AERONAVE_PA();
                    o_T_Genm_Aeronave_PA.datosTanques = new T_GENM_TANQUES_PA();
                    o_T_Genm_Aeronave_PA.datoAvionica = new T_GENM_EQUIPO_AVIONICA_PA();
                    o_T_Genm_Aeronave_PA.datoOperaciones = new T_GENM_DATOS_OPERACIONALES_PA();
                    o_T_Genm_Aeronave_PA.listaDeclaracionConformidad = new List<T_GEND_ITEM_CONFORMIDAD_PA>();

                    o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante = new T_GENM_PERSONA_NATURAL();
                    o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Aeronave_PA.datosSolicitante.ContactoRepre = new T_GENM_CONTACTO();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Aeronave_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.FECHA_FABRICACION = DataUtil.ObjectToDateTime(dr["FECHA_FABRICACION"]);
                        o_T_Genm_Aeronave_PA.HORAS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["HORAS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.MINUTOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTOS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.CICLOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CICLOS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XESTADO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.FECHA_INSCRIPCION = DataUtil.ObjectToDateTime(dr["FECHA_INSCRIPCION"]);
                        o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XSOLICITUD_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.FECHA_INFORMACION = DataUtil.ObjectToDateTime(dr["FECHA_INFORMACION"]);
                        o_T_Genm_Aeronave_PA.VIGENCIA_MATRICULA = DataUtil.ObjectToDateTime(dr["VIGENCIA_MATRICULA"]);
                        o_T_Genm_Aeronave_PA.VIGENCIA_CERTI_AERONAV = DataUtil.ObjectToDateTime(dr["VIGENCIA_CERTI_AERONAV"]);
                        o_T_Genm_Aeronave_PA.FLG_SIN_VIGENCIA = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_SIN_VIGENCIA"]));
                        o_T_Genm_Aeronave_PA.FLG_SIN_VIGENCIA_AERONAVE = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_SIN_VIGENCIA_AERONAVE"]));

                    }
                    //datos aeronave
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_SOLICITANTE_PA o_T_Genm_Solicitante = new T_GENM_SOLICITANTE_PA();
                        o_T_Genm_Solicitante.XSOLICITANTE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XPERSONA_NATURAL_REPRE = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL_REPRE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XCONDICION_SOLIC_PA = CShrapEncryption.EncryptString(dr["ID_CONDICION_SOLIC_PA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante = o_T_Genm_Solicitante;
                    }


                    //datos solicitante
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_T_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();

                        o_T_Genm_Persona_Natural.NUMERO_DOCUMENTO = DataUtil.NullString(dr["NUMERO_DOCUMENTO"]).ToString().Trim();
                        o_T_Genm_Persona_Natural.NOMBRE_COMPLETO = dr["APELLIDO_PATERNO"].ToString().Trim() + " " + dr["APELLIDO_MATERNO"].ToString().Trim() + " " + dr["NOMBRES"].ToString().Trim();
                        o_T_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante = o_T_Genm_Persona_Natural;
                    }
                    //datos solicitante natural
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        o_T_Genm_Persona_Juridica.RUC = dr["RUC"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.DIRECCION_COMPLETA = dr["DIRECCION"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = o_T_Genm_Persona_Juridica;
                    }
                    //datos solicitante contacto
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_CONTACTO o_T_Genm_Contacto = new T_GENM_CONTACTO();
                        o_T_Genm_Contacto.CARGO_DESCRIPCION = dr["DESCRIPCION_CARGO"].ToString().Trim();
                        o_T_Genm_Contacto.NOMBRE_COMPLETO = dr["APELLIDO_PATERNO"].ToString().Trim() + " " + dr["APELLIDO_MATERNO"].ToString().Trim() + " " + dr["NOMBRES"].ToString().Trim();
                        o_T_Genm_Contacto.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        o_T_Genm_Contacto.CORREO = dr["CORREO"].ToString().Trim();
                        o_T_Genm_Contacto.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.ContactoRepre = o_T_Genm_Contacto;
                    }

                    cn.Close();

                    return o_T_Genm_Aeronave_PA;
                }
            }
        }

        public List<T_GENM_AERONAVE_PA> prd_select_cambios_aeronavepa(string txtMatricula, string txtRazonSocial)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_cambios_aeronavepa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_ConsultarAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_GENM_CAMBIO_AERONAVE = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_CAMBIOAERONAVE = new T_GENM_AERONAVE_PA();

                        o_TGENM_CAMBIOAERONAVE.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOAERONAVE.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.XDESMODELO = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.XFECHAFABRICACION = dr["FECHA_FABRICACION"].ToString().Trim();
                        l_GENM_CAMBIO_AERONAVE.Add(o_TGENM_CAMBIOAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_CAMBIO_AERONAVE;
                }
            }
        }

        public List<T_GENM_AERONAVE_PA> prd_sel_dato_cambio_aeronave(string XAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_dato_cambio_aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datos_Cambio_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_GENM_DATOS_CAMBIO_AERONAVE = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_DATOSCAMBIOAERONAVE = new T_GENM_AERONAVE_PA();

                        o_TGENM_DATOSCAMBIOAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XFECHAFABRICACION = dr["FECHA_FABRICACION"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.HORAS_AERONAVE = dr["HORAS_AERONAVE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.CICLOS_AERONAVE = dr["CICLOS_AERONAVE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XESTADO_AERONAVE_PA = dr["ESTADO_AERONAVE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XFABRIMODEL = dr["FABRI_MODE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSCAMBIOAERONAVE.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSCAMBIOAERONAVE.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSCAMBIOAERONAVE.MINUTOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTOS_VUELO"].ToString().Trim()));
                        o_TGENM_DATOSCAMBIOAERONAVE.XHORA_ULTIMO_OH = Convert.ToInt32(DataUtil.ObjectToInt32(dr["HORA_ULTIMO_OH"].ToString().Trim()));
                        o_TGENM_DATOSCAMBIOAERONAVE.XMINUTO_ULTIMO_OH = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTO_ULTIMO_OH"].ToString().Trim()));
                        o_TGENM_DATOSCAMBIOAERONAVE.XCICLO_MINUTO_OH = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CICLO_MINUTO_OH"].ToString().Trim()));

                        o_TGENM_DATOSCAMBIOAERONAVE.FECHA_TURNM = DataUtil.ObjectToDateTime(dr["FECHA_TURNM"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.TBO_HORA = DataUtil.ObjectToInt32(dr["TBO_HORA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.TSO_HORA = DataUtil.ObjectToInt32(dr["TSO_HORA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.REMANENTE_TOH_HORA = DataUtil.ObjectToInt32(dr["REMANENTE_TOH_HORA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.REMANENTE_TOH_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_TOH_MINUTO"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.FECHA_CURM = DataUtil.ObjectToDateTime(dr["FECHA_CURM"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.CBO_HORA = DataUtil.ObjectToInt32(dr["CBO_HORA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.CSO_HORA = DataUtil.ObjectToInt32(dr["CSO_HORA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.REMANENTE_COH_HORA = DataUtil.ObjectToInt32(dr["REMANENTE_COH_HORA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.XFECHA_TURNM = dr["XFECHA_TURNM"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XFECHA_CURM = dr["XFECHA_CURM"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.SITUACION_BANDEJA = DataUtil.ObjectToInt32(dr["ID_SITUACION_BANDEJA"]);
                        o_TGENM_DATOSCAMBIOAERONAVE.XTIPO_SITUACION = dr["ID_SITUACION_AERONAVE_PA"].ToString().Trim();

                        o_TGENM_DATOSCAMBIOAERONAVE.XMES = dr["ID_MES"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XANO = dr["ID_ANO"].ToString().Trim();

                        l_GENM_DATOS_CAMBIO_AERONAVE.Add(o_TGENM_DATOSCAMBIOAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_DATOS_CAMBIO_AERONAVE;
                }
            }
        }

        public List<T_GENM_AERONAVE_PA> prd_sel_dato_aer_contregistro(string XCONTREGISTRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_dato_cambio_aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCONTREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datos_Cambio_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_GENM_DATOS_CAMBIO_AERONAVE = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_DATOSCAMBIOAERONAVE = new T_GENM_AERONAVE_PA();

                        o_TGENM_DATOSCAMBIOAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XFECHAFABRICACION = dr["FECHA_FABRICACION"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.HORAS_AERONAVE = dr["HORAS_AERONAVE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.CICLOS_AERONAVE = dr["CICLOS_AERONAVE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XESTADO_AERONAVE_PA = dr["ESTADO_AERONAVE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XFABRIMODEL = dr["FABRI_MODE"].ToString().Trim();
                        o_TGENM_DATOSCAMBIOAERONAVE.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSCAMBIOAERONAVE.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSCAMBIOAERONAVE.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSCAMBIOAERONAVE.MINUTOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTOS_VUELO"].ToString().Trim()));
                        o_TGENM_DATOSCAMBIOAERONAVE.XHORA_ULTIMO_OH = Convert.ToInt32(DataUtil.ObjectToInt32(dr["HORA_ULTIMO_OH"].ToString().Trim()));
                        o_TGENM_DATOSCAMBIOAERONAVE.XMINUTO_ULTIMO_OH = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTO_ULTIMO_OH"].ToString().Trim()));
                        o_TGENM_DATOSCAMBIOAERONAVE.XCICLO_MINUTO_OH = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CICLO_MINUTO_OH"].ToString().Trim()));



                        l_GENM_DATOS_CAMBIO_AERONAVE.Add(o_TGENM_DATOSCAMBIOAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_DATOS_CAMBIO_AERONAVE;
                }
            }
        }

        public List<T_GENM_AERONAVE_PA> prd_sel_cambio_aeronave_pa(string txtMatricula, string txtRazonSocial, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_cambio_aeronave_pa", cn))
                {

                    txtRazonSocial = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial;
                    cmd.Parameters.Add("Out_Cur_ConsultarAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_GENM_CAMBIO_AERONAVE = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_CAMBIOAERONAVE = new T_GENM_AERONAVE_PA();

                        o_TGENM_CAMBIOAERONAVE.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOAERONAVE.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.XDESMODELO = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.XFECHAFABRICACION = dr["FECHA_FABRICACION"].ToString().Trim();
                        o_TGENM_CAMBIOAERONAVE.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_CAMBIO_AERONAVE.Add(o_TGENM_CAMBIOAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_CAMBIO_AERONAVE;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_aeronave_pa_i(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_aeronave_pa_i", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_AERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Numeroserie", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.NUMERO_SERIE;
                    cmd.Parameters.Add("In_Fechafabricacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.VIGENCIA_MATRICULA;
                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XFABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XMODELO_PA, VariablesWeb.AuthKey));                   
                    cmd.Parameters.Add("In_Fechainscripcion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.FECHA_INSCRIPCION;
                    cmd.Parameters.Add("In_Idtipoaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XTIPO_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idtipoasignacionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Solicitudaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_AERONAVEPA.XSOLICITUD_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fechainformacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_AERONAVEPA.VIGENCIA_CERTI_AERONAV;                    
                    cmd.Parameters.Add("In_HorasVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.HORAS_VUELO);
                    cmd.Parameters.Add("In_MinutosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.MINUTOS_VUELO);
                    cmd.Parameters.Add("In_CiclosVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_AERONAVEPA.CICLOS_VUELO);
                    cmd.Parameters.Add("In_Flg_Sin_Vigencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_TGENM_AERONAVEPA.FLG_SIN_VIGENCIA));
                    cmd.Parameters.Add("In_Flg_Sin_Vigencia_Aero", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_TGENM_AERONAVEPA.FLG_SIN_VIGENCIA_AERONAVE));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());
                    return result;

                }
            }
        }


        public List<BEConsultaInfoAeronavePA> prdListaInformacion(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_InfoFast_Aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helicopteros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trenes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Accidentes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Operacional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    var Int_Id_Aeronave_PA=0;
                    var Int_Id_Contregistro = 0;
                    bool _flg_editar = false;

                    if (Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())))
                    {


                            //Solo Actualiza el tipo de servicio el sr Quispe
                            if (VariablesWeb.oT_Genm_Usuario.ID_USUARIO == 1008 || VariablesWeb.oT_Genm_Usuario.ID_USUARIO == 1228)
                            {
                                _flg_editar = true;
                            }

                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = null;
                                List<T_GENM_HELICES_PA> l_Genm_Helices_PA = null;

                                List<T_GENM_TRENES_PA> l_Genm_Trenes_PA = null;
                                List<T_GENM_HELICOPTERO_PA> l_Genm_Helicoptero_PA = null;

                                List<T_GEND_ACCIDENTES_AEREO_PA> l_Gend_Accidentes_PA = null;


                                BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                                o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional = new T_GENM_DATOS_OPERACIONALES_PA();

                                Int_Id_Aeronave_PA= Convert.ToInt32(dr["ID_AERONAVE_PA"].ToString());
                                Int_Id_Contregistro = Convert.ToInt32(dr["CONTREGISTRO"].ToString());

                                o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                                o_Genm_Consulta_Info_PA.XID_AERONAVE_PA =CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                                o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();

                                o_Genm_Consulta_Info_PA.DESC_TIPO_AERONAVE = dr["DESC_TIPO_AERONAVE"].ToString().Trim();

                                o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.ANO_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]).ToString("yyyy");
                                o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.XID_TIPO_SERVICIO_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(),VariablesWeb.AuthKey);
                                o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.DESC_ESTADO = dr["DESC_ESTADO_AERONAVE"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                                o_Genm_Consulta_Info_PA.UNI_MEDIDA_PESO_BSICO_VACIO = " "+dr["UNI_MEDIDA"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.STR_FECHA_CERT_OTOR =dr["STR_FECHA_CERT_OTOR"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.STR_FECHA_CERT_VENC = dr["STR_FECHA_CERT_VENC"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.STR_FECHA_VENC_PESO_BAL = dr["STR_FECHA_VENC_PESO_BAL"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.STR_FECHA_VENC_ALTIMERO = dr["STR_FECHA_VENC_ALTIMERO"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.STR_FECHA_VENC_COMP_MAG = dr["STR_FECHA_VENC_COMP_MAG"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.FEC_VENC_VELOCIMETRO = dr["FEC_VENC_VELOCIMETRO"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.FEC_VENC_ESTATICA = dr["FEC_VENC_ESTATICA"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.FEC_VENC_ATC = dr["FEC_VENC_ATC"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.STR_FECHA_VIG_SUNARP = dr["STR_FECHA_VIG_SUNARP"].ToString().Trim();
                                o_Genm_Consulta_Info_PA.FLG_EDITAR = _flg_editar;


                                    l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                                    foreach (DataRow dr1 in ds.Tables[1].Rows)
                                    {
                                        if(Convert.ToInt32(dr1["ID_AERONAVE_PA"])==Int_Id_Aeronave_PA)
                                        {
                                            T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA();
                                            o_Genm_Motor_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr1["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr1["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr1["NUMERO_SERIE"].ToString();
                                            o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr1["DESCRIPCION_FABRICANTE"].ToString();
                                            o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr1["DESCRIPCION_MODELO"].ToString();
                                            o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr1["DESCRIPCION_POSICION"].ToString();
                                            o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr1["ITEM"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Motor_Aeronave_PA.DESC_PROPULSION = dr1["DESC_PROPULSION"].ToString();
                                            l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                                        }
                                    }

                                    l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                                    foreach (DataRow dr2 in ds.Tables[2].Rows)
                                    {
                                        if (Convert.ToInt32(dr2["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                                        {

                                            T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                                            o_Genm_Helices_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr2["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr2["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Helices_PA.NUMERO_SERIE = dr2["NUMERO_SERIE"].ToString();
                                            o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr2["DESCRIPCION_FABRICANTE"].ToString();
                                            o_Genm_Helices_PA.DESCRIPCION_MODELO = dr2["DESCRIPCION_MODELO"].ToString();
                                            o_Genm_Helices_PA.DESCRIPCION_POSICION = dr2["DESCRIPCION_POSICION"].ToString();
                                            o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr2["ITEM"].ToString(), VariablesWeb.AuthKey);

                                            l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                                        }
                                    }

                                    l_Genm_Helicoptero_PA = new List<T_GENM_HELICOPTERO_PA>();

                                    foreach (DataRow dr3 in ds.Tables[3].Rows)
                                    {
                                        if (Convert.ToInt32(dr3["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                                        {
                                            T_GENM_HELICOPTERO_PA o_Genm_Helicoptero_PA = new T_GENM_HELICOPTERO_PA();
                                            o_Genm_Helicoptero_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr3["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Helicoptero_PA.XHELICOPTERO_PA = CShrapEncryption.EncryptString(dr3["ID_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Helicoptero_PA.DESCRIPCION_TIPO = dr3["DESC_TIPO_HELICOPTERO"].ToString();
                                            o_Genm_Helicoptero_PA.DESCRIPCION_FABRICANTE = dr3["DESC_FABRICANTE"].ToString();
                                            o_Genm_Helicoptero_PA.DESCRIPCION_MODELO = dr3["DESC_MODELO"].ToString();
                                            o_Genm_Helicoptero_PA.NUMERO_SERIE = dr3["NUMERO_SERIE"].ToString();

                                            l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                                        }
                                    }

                                    l_Genm_Trenes_PA = new List<T_GENM_TRENES_PA>();

                                    foreach (DataRow dr4 in ds.Tables[4].Rows)
                                    {
                                        if (Convert.ToInt32(dr4["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                                        {

                                            T_GENM_TRENES_PA o_Genm_Trenes_PA = new T_GENM_TRENES_PA();
                                            o_Genm_Trenes_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr4["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Trenes_PA.XTRENES_PA = CShrapEncryption.EncryptString(dr4["ID_TRENES_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Trenes_PA.DESCRIPCION_POSICION = dr4["DESCRIPCION_POSICION"].ToString();
                                            o_Genm_Trenes_PA.DESCRIPCION_MODELO = dr4["DESCRIPCION_MODELO"].ToString();
                                            o_Genm_Trenes_PA.DESCRIPCION_TIPO = dr4["DESC_TIPO_TRENES"].ToString();
                                            o_Genm_Trenes_PA.NUMERO_PARTE = dr4["NUMERO_PARTE"].ToString();
                                            o_Genm_Trenes_PA.NUMERO_SERIE = dr4["NUMERO_SERIE"].ToString();

                                            l_Genm_Trenes_PA.Add(o_Genm_Trenes_PA);
                                        }
                                    }


                                    l_Gend_Accidentes_PA = new List<T_GEND_ACCIDENTES_AEREO_PA>();

                                    foreach (DataRow dr5 in ds.Tables[5].Rows)
                                    {
                                        if (Convert.ToInt32(dr5["CONTREGISTRO"]) == Int_Id_Contregistro)
                                        {

                                            T_GEND_ACCIDENTES_AEREO_PA o_Genm_Accidentes_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                                            o_Genm_Accidentes_PA.CORRE = Convert.ToInt32(dr5["CORRE"].ToString());
                                            o_Genm_Accidentes_PA.DESC_SITUACION = dr5["TIP_ACCIDENTE"].ToString();
                                            o_Genm_Accidentes_PA.FEC_FINAL = dr5["FECHA"].ToString();
                                            o_Genm_Accidentes_PA.XPAIS = dr5["NOM_PAIS"].ToString();
                                            o_Genm_Accidentes_PA.UBIGEO = dr5["UBIGEO"].ToString();
                                            o_Genm_Accidentes_PA.XLUGARTRAMO = dr5["DESC_TRAMO"].ToString();

                                            o_Genm_Accidentes_PA.CANT_TRIP = Convert.ToInt32(dr5["CANT_TRIP"].ToString());
                                            o_Genm_Accidentes_PA.CANT_PASJ = Convert.ToInt32(dr5["CANT_PASJ"].ToString());

                                            l_Gend_Accidentes_PA.Add(o_Genm_Accidentes_PA);
                                        }
                                    }

                                    foreach (DataRow dr6 in ds.Tables[6].Rows)
                                    {
                                        if (Convert.ToInt32(dr6["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                                        {

                                            
                                            o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr6["ID_AERONAVE_PA"]);
                                            o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional.XAERONAVE_PA = CShrapEncryption.EncryptString(dr6["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional.XDATOS_OPERACIONALES_PA = CShrapEncryption.EncryptString(dr6["ID_DATOS_OPERACIONALES_PA"].ToString(), VariablesWeb.AuthKey);
                                            o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional.CAPACIDAD_CARGA_UTIL = DataUtil.ObjectToStringTryParse(dr6["CAPACIDAD_CARGA_UTIL"]) + ' ' + DataUtil.ObjectToStringTryParse(dr6["DESC_UNI_UTIL"]);
                                            o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional.CAPACIDAD_CARGA_BODEGAS = DataUtil.ObjectToStringTryParse(dr6["CAPACIDAD_CARGA_BODEGAS"]) + ' ' + DataUtil.ObjectToStringTryParse(dr6["DESC_UNI_BODE"]);
                                            o_Genm_Consulta_Info_PA.o_T_Genm_Datos_Operacional.NRO_PASAJEROS_MAXIMO = DataUtil.ObjectToIntTryParse(dr6["NRO_PASAJEROS_MAXIMO"]);
                                            
                                        }
                                    }

                                    o_Genm_Consulta_Info_PA.l_GENM_MOTOR_AERONAVE_PA = l_Genm_Motor_Aeronave_PA;
                                    o_Genm_Consulta_Info_PA.l_GENM_HELICES_PA = l_Genm_Helices_PA;

                                    o_Genm_Consulta_Info_PA.l_Genm_Helicoptero_PA = l_Genm_Helicoptero_PA;
                                    o_Genm_Consulta_Info_PA.l_Genm_Trenes_PA = l_Genm_Trenes_PA;

                                    o_Genm_Consulta_Info_PA.l_Gend_Accidentes_PA = l_Gend_Accidentes_PA;
                                    l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);
                            }
                    }

                    cn.Close();

                    return l_Genm_Consulta_Info_PA;



                }
            }
        }


        public List<BEConsultaInfoAeronavePA> InformacionAeronaveIntranet(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_Info_Intranet_Aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DIRECCION_EMPRESA = dr["DIRECCION_EMPRESA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.TELEFONO_EMPRESA = dr["TELEFONO_EMPRESA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ANO_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]).ToString("yyyy");
                        o_Genm_Consulta_Info_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_ESTADO = dr["DESC_ESTADO_AERONAVE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_OTOR = dr["STR_FECHA_CERT_OTOR"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_VENC = dr["STR_FECHA_CERT_VENC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VIG_SUNARP = dr["STR_FECHA_VIG_SUNARP"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_PAIS = dr["DESC_PAIS"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_CATEGORIA = dr["DESC_CATEGORIA"].ToString().Trim();

                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);
                    }

                    cn.Close();
                    return l_Genm_Consulta_Info_PA;
                }
            }
        }

        public Dictionary<string, object> prd_MigraAeronave(string matricula="")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LOAD_PARQUE_AEREO.Prd_Export_Matricula_PA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Var_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = matricula.ToUpper();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim()); 
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_IdJuridico(string matricula = "", string ruc="")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LOAD_PARQUE_AEREO.Prd_Actualiza_Id_Juridico", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Var_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = matricula.ToUpper();
                    cmd.Parameters.Add("Var_Ruc", OracleDbType.Varchar2, ParameterDirection.Input).Value = ruc.ToUpper();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[3].Value.ToString().Trim());
                    return result;

                }
            }
        }


        public List<BEConsultaInfoAeronavePA> prdConsultaInformacionAeronave(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_InfoFast_Aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(MATRICULA.Trim(),VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAP = dr["RAP"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.XCONTREGISTRO =  CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.FECHA_FABRICACION = DataUtil.ObjectToString(dr["FECHA_FABRICACION"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.DESC_TIPO_SERVICIO = DataUtil.ObjectToString(dr["DESC_TIPO_SERVICIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.THORAS = DataUtil.ObjectToString(dr["THORAS"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.TCICLOS = DataUtil.ObjectToString(dr["TCICLOS"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.DESCRIPCION_CARGO = DataUtil.ObjectToString(dr["DESCRIPCION_CARGO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.CORREO = DataUtil.ObjectToString(dr["CORREO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"].ToString().Trim());

                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);
                    }

                    cn.Close();
                    return l_Genm_Consulta_Info_PA;
                }
            }
        }

        public BEConsultaInfoAeronavePA prdConsultaHInformacionAeronave(string XID_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_HInfo_Aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAP = dr["RAP"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.FECHA_FABRICACION = DataUtil.ObjectToString(dr["FECHA_FABRICACION"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.DESC_TIPO_SERVICIO = DataUtil.ObjectToString(dr["DESC_TIPO_SERVICIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.THORAS = DataUtil.ObjectToString(dr["THORAS"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.TCICLOS = DataUtil.ObjectToString(dr["TCICLOS"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.DESCRIPCION_CARGO = DataUtil.ObjectToString(dr["DESCRIPCION_CARGO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.CORREO = DataUtil.ObjectToString(dr["CORREO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"].ToString().Trim());

                    }

                    cn.Close();
                    return o_Genm_Consulta_Info_PA;
                }
            }
        }

        public List<BEAutocomplete> prd_list_matricula_pj(string Filtro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_list_matricula_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_AERONAVE_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_AERONAVE_PA = new BEAutocomplete();
                        o_TGENM_AERONAVE_PA.value = CShrapEncryption.EncryptString(dr["MATRICULA_ID"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_AERONAVE_PA.label = dr["MATRICULA"].ToString().Trim();
                        l_TGENM_AERONAVE_PA.Add(o_TGENM_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_TGENM_AERONAVE_PA;
                }
            }
        }



        public List<BEConsultaInfoAeronavePA> prd_get_datos_aeronave_pj(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_datos_aeronave_pj", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    var Int_Id_Aeronave_PA = 0;
                    
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = null;
                        List<T_GENM_HELICES_PA> l_Genm_Helices_PA = null;

                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        Int_Id_Aeronave_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"].ToString());

                        o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ANO_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]).ToString("yyyy");
                        o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.XID_TIPO_SERVICIO_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_ESTADO = dr["DESC_ESTADO_AERONAVE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.UNI_MEDIDA_PESO_BSICO_VACIO = " " + dr["UNI_MEDIDA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_OTOR = dr["STR_FECHA_CERT_OTOR"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_VENC = dr["STR_FECHA_CERT_VENC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_PESO_BAL = dr["STR_FECHA_VENC_PESO_BAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_ALTIMERO = dr["STR_FECHA_VENC_ALTIMERO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_COMP_MAG = dr["STR_FECHA_VENC_COMP_MAG"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_VELOCIMETRO = dr["FEC_VENC_VELOCIMETRO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_ESTATICA = dr["FEC_VENC_ESTATICA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_ATC = dr["FEC_VENC_ATC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VIG_SUNARP = dr["STR_FECHA_VIG_SUNARP"].ToString().Trim();
                        


                        l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {
                            if (Convert.ToInt32(dr1["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                            {
                                T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA();
                                o_Genm_Motor_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr1["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr1["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr1["NUMERO_SERIE"].ToString();
                                o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr1["DESCRIPCION_FABRICANTE"].ToString();
                                o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr1["DESCRIPCION_MODELO"].ToString();
                                o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr1["DESCRIPCION_POSICION"].ToString();
                                o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr1["ITEM"].ToString(), VariablesWeb.AuthKey);
                                l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                            }
                        }

                        l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                        foreach (DataRow dr2 in ds.Tables[2].Rows)
                        {
                            if (Convert.ToInt32(dr2["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                            {

                                T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                                o_Genm_Helices_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr2["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr2["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Helices_PA.NUMERO_SERIE = dr2["NUMERO_SERIE"].ToString();
                                o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr2["DESCRIPCION_FABRICANTE"].ToString();
                                o_Genm_Helices_PA.DESCRIPCION_MODELO = dr2["DESCRIPCION_MODELO"].ToString();
                                o_Genm_Helices_PA.DESCRIPCION_POSICION = dr2["DESCRIPCION_POSICION"].ToString();
                                o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr2["ITEM"].ToString(), VariablesWeb.AuthKey);

                                l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                            }
                        }

                        o_Genm_Consulta_Info_PA.l_GENM_MOTOR_AERONAVE_PA = l_Genm_Motor_Aeronave_PA;
                        o_Genm_Consulta_Info_PA.l_GENM_HELICES_PA = l_Genm_Helices_PA;
                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);


                    }

                    cn.Close();

                    return l_Genm_Consulta_Info_PA;



                }
            }
        }


        public List<T_GENM_AERONAVE_PA> prd_list_matricula_pjExtranet(string Filtro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_list_matricula_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey).ToUpper();
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_TGENM_AERONAVE_PA = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                        o_TGENM_AERONAVE_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["MATRICULA_ID"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_AERONAVE_PA.XCONTREGISTRO = dr["SHORT_MATRICULA"].ToString().Trim();
                        l_TGENM_AERONAVE_PA.Add(o_TGENM_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_TGENM_AERONAVE_PA;
                }
            }
        }

        public List<BEConsultaInfoAeronavePA> prd_Export_Datos_aeronave_pj(string XI_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.Prd_Export_AeronaveDatos", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XI_AERONAVE_PA.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aeronaves", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ANO_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]).ToString("yyyy");
                        o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.XID_TIPO_SERVICIO_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_ESTADO = dr["DESC_ESTADO_AERONAVE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.XPESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.UNI_MEDIDA_PESO_BSICO_VACIO = " " + dr["UNI_MEDIDA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_OTOR = dr["STR_FECHA_CERT_OTOR"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_VENC = dr["STR_FECHA_CERT_VENC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_PESO_BAL = dr["STR_FECHA_VENC_PESO_BAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_ALTIMERO = dr["STR_FECHA_VENC_ALTIMERO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_COMP_MAG = dr["STR_FECHA_VENC_COMP_MAG"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_VELOCIMETRO = dr["FEC_VENC_VELOCIMETRO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_ESTATICA = dr["FEC_VENC_ESTATICA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_ATC = dr["FEC_VENC_ATC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VIG_SUNARP = dr["STR_FECHA_VIG_SUNARP"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_DOC_SUNARP = dr["STR_DOC_SUNARP"].ToString().Trim();

                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);
                    }

                    cn.Close();

                    return l_Genm_Consulta_Info_PA;



                }
            }
        }


        public List<BEConsultaInfoAeronavePA> Prd_FormatoH_1(string Id_Situacion, string Id_Anio, string Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.PRD_REPORT_H_OACI_1", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Situacion.Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Anio.Trim());
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Mes.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Matriculas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    var Int_Id_Aeronave_PA = 0;
                    var Int_Id_Contregistro = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        Int_Id_Aeronave_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"].ToString());
                        Int_Id_Contregistro = Convert.ToInt32(dr["CONTREGISTRO"].ToString());
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ID_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_TIPO_AERONAVE_PA"].ToString());
                        o_Genm_Consulta_Info_PA.STR_FECHA_INSCRIPCION = dr["FECHA_INSCRIPCION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_TIPO_AERONAVE = dr["DESC_TIPO_AERONAVE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ID_SITUACION_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                        o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ID_TIPO_SERVICIO_PA = Convert.ToInt32(dr["ID_TIPO_SERVICIO_PA"].ToString());
                        o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_CLAVE_MODELO = dr["STR_CLAVE_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.UNI_MEDIDA_PESO_BSICO_VACIO = " " + dr["UNI_MEDIDA"].ToString().Trim();

                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);
                    }

                    cn.Close();

                    return l_Genm_Consulta_Info_PA;



                }
            }
        }

        public T_GENM_AERONAVE_PA prd_sel_parque_aero_extranet(T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_sel_parque_aero_extranet", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Aeronave_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PerJurSol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Aeronave_PA.datosSolicitante = new T_GENM_SOLICITANTE_PA();
                    o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Aeronave_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_T_Genm_Aeronave_PA.FECHA_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]);
                        o_T_Genm_Aeronave_PA.HORAS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["HORAS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.MINUTOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["MINUTOS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.CICLOS_VUELO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CICLOS_VUELO"].ToString().Trim()));
                        o_T_Genm_Aeronave_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XESTADO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim());
                        o_T_Genm_Aeronave_PA.FECHA_INSCRIPCION = Convert.ToDateTime(dr["FECHA_INSCRIPCION"]);
                        o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XSOLICITUD_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.FECHA_INFORMACION = Convert.ToDateTime(dr["FECHA_INFORMACION"]);
                        o_T_Genm_Aeronave_PA.FECHA_TURNM = DataUtil.ObjectToDateTime(dr["FECHA_TURNM"]);
                        o_T_Genm_Aeronave_PA.TBO_HORA = DataUtil.ObjectToInt32(dr["TBO_HORA"]);
                        o_T_Genm_Aeronave_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"]);
                        o_T_Genm_Aeronave_PA.TSO_HORA = DataUtil.ObjectToInt32(dr["TSO_HORA"]);
                        o_T_Genm_Aeronave_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"]);
                        o_T_Genm_Aeronave_PA.REMANENTE_TOH_HORA = DataUtil.ObjectToInt32(dr["REMANENTE_TOH_HORA"]);
                        o_T_Genm_Aeronave_PA.REMANENTE_TOH_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_TOH_MINUTO"]);
                        o_T_Genm_Aeronave_PA.FECHA_CURM = DataUtil.ObjectToDateTime(dr["FECHA_CURM"]);
                        o_T_Genm_Aeronave_PA.CBO_HORA = DataUtil.ObjectToInt32(dr["CBO_HORA"]);
                        o_T_Genm_Aeronave_PA.CSO_HORA = DataUtil.ObjectToInt32(dr["CSO_HORA"]);
                        o_T_Genm_Aeronave_PA.REMANENTE_COH_HORA = DataUtil.ObjectToInt32(dr["REMANENTE_COH_HORA"]);

                        o_T_Genm_Aeronave_PA.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    //datos aeronave
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_SOLICITANTE_PA o_T_Genm_Solicitante = new T_GENM_SOLICITANTE_PA();
                        o_T_Genm_Solicitante.XSOLICITANTE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XPERSONA_NATURAL_REPRE = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL_REPRE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Solicitante.XCONDICION_SOLIC_PA = CShrapEncryption.EncryptString(dr["ID_CONDICION_SOLIC_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Aeronave_PA.datosSolicitante = o_T_Genm_Solicitante;
                    }


                    //datos solicitante persona juridica
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();

                        o_T_Genm_Persona_Juridica.RUC = dr["RUC"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.DIRECCION_COMPLETA = dr["DIRECCION"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = o_T_Genm_Persona_Juridica;
                    }



                    cn.Close();

                    return o_T_Genm_Aeronave_PA;
                }
            }
        }

        public List<BEConsultaInfoAeronavePA> Prd_ListaFormatoH_1(string Fabricante, string modelo, string TipoAeronave, string Anio, string Mes, string In_Id_Situacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.PRD_LISTA_REPORT_H_OACI_1", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Str_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = Fabricante.Trim();
                    cmd.Parameters.Add("Str_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = modelo.Trim();
                    cmd.Parameters.Add("Str_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = TipoAeronave.Trim();
                    cmd.Parameters.Add("Str_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = Anio.Trim();
                    cmd.Parameters.Add("Str_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Mes.Trim();
                    cmd.Parameters.Add("In_Id_Situacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Situacion.Trim();
                    cmd.Parameters.Add("Out_Cur_Aeronaves", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    var Int_Id_Aeronave_PA = 0;
                    var Int_Id_Contregistro = 0;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        Int_Id_Aeronave_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"].ToString());
                        Int_Id_Contregistro = Convert.ToInt32(dr["CONTREGISTRO"].ToString());
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ID_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_TIPO_AERONAVE_PA"].ToString());
                        o_Genm_Consulta_Info_PA.STR_FECHA_INSCRIPCION = dr["FECHA_INSCRIPCION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_TIPO_AERONAVE = dr["DESC_TIPO_AERONAVE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ID_SITUACION_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                        o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ID_TIPO_SERVICIO_PA = Convert.ToInt32(dr["ID_TIPO_SERVICIO_PA"].ToString());
                        o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_CLAVE_MODELO = dr["STR_CLAVE_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.UNI_MEDIDA_PESO_BSICO_VACIO = " " + dr["UNI_MEDIDA"].ToString().Trim();

                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);
                    }

                    cn.Close();

                    return l_Genm_Consulta_Info_PA;

                }
            }
        }

        public List<T_GENM_AERONAVE_PA> prd_sel_matricula_ids()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_sel_matricula_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_GENM_AERONAVE = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_AERONAVE = new T_GENM_AERONAVE_PA();

                        o_TGENM_AERONAVE.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["MATRICULA_ID"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_AERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();

                        l_GENM_AERONAVE.Add(o_TGENM_AERONAVE);
                    }

                    cn.Close();
                    return l_GENM_AERONAVE;
                }
            }
        }


        //INFORMACION BASICA DE AERONAVE

        public List<BEConsultaInfoAeronavePA> prdListaDetalleAeronave(string XID_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.PRD_MSELECT_INFO_AERONAVE", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_AERONAVE_PA.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helicopteros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Trenes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Accidentes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEConsultaInfoAeronavePA> l_Genm_Consulta_Info_PA = new List<BEConsultaInfoAeronavePA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    var Int_Id_Aeronave_PA = 0;
                    var Int_Id_Contregistro = 0;
                    bool _flg_editar = false;

                    //Solo Actualiza el tipo de servicio el sr Quispe
                    if (VariablesWeb.oT_Genm_Usuario.ID_USUARIO == 1008 || VariablesWeb.oT_Genm_Usuario.ID_USUARIO == 1228)
                    {
                        _flg_editar = true;
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = null;
                        List<T_GENM_HELICES_PA> l_Genm_Helices_PA = null;

                        List<T_GENM_TRENES_PA> l_Genm_Trenes_PA = null;
                        List<T_GENM_HELICOPTERO_PA> l_Genm_Helicoptero_PA = null;

                        List<T_GEND_ACCIDENTES_AEREO_PA> l_Gend_Accidentes_PA = null;

                        BEConsultaInfoAeronavePA o_Genm_Consulta_Info_PA = new BEConsultaInfoAeronavePA();

                        Int_Id_Aeronave_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"].ToString());
                        Int_Id_Contregistro = Convert.ToInt32(dr["CONTREGISTRO"].ToString());

                        o_Genm_Consulta_Info_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();

                        o_Genm_Consulta_Info_PA.DESC_TIPO_AERONAVE = dr["DESC_TIPO_AERONAVE"].ToString().Trim();

                        o_Genm_Consulta_Info_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.ANO_FABRICACION = Convert.ToDateTime(dr["FECHA_FABRICACION"]).ToString("yyyy");
                        o_Genm_Consulta_Info_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.XID_TIPO_SERVICIO_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Consulta_Info_PA.DESC_SERVICIO = dr["DESC_SERVICIO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_ESTADO = dr["DESC_ESTADO_AERONAVE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.DESC_MODELO = dr["DESC_MODELO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.PESO_BASICO_VACIO = Convert.ToDecimal(dr["PESO_BASICO_VACIO"].ToString().Trim());
                        o_Genm_Consulta_Info_PA.UNI_MEDIDA_PESO_BSICO_VACIO = " " + dr["UNI_MEDIDA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_OTOR = dr["STR_FECHA_CERT_OTOR"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_CERT_VENC = dr["STR_FECHA_CERT_VENC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_PESO_BAL = dr["STR_FECHA_VENC_PESO_BAL"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_ALTIMERO = dr["STR_FECHA_VENC_ALTIMERO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VENC_COMP_MAG = dr["STR_FECHA_VENC_COMP_MAG"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_VELOCIMETRO = dr["FEC_VENC_VELOCIMETRO"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_ESTATICA = dr["FEC_VENC_ESTATICA"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FEC_VENC_ATC = dr["FEC_VENC_ATC"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.STR_FECHA_VIG_SUNARP = dr["STR_FECHA_VIG_SUNARP"].ToString().Trim();
                        o_Genm_Consulta_Info_PA.FLG_EDITAR = _flg_editar;


                        l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {
                            if (Convert.ToInt32(dr1["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                            {
                                T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA();
                                o_Genm_Motor_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr1["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr1["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr1["NUMERO_SERIE"].ToString();
                                o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr1["DESCRIPCION_FABRICANTE"].ToString();
                                o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr1["DESCRIPCION_MODELO"].ToString();
                                o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr1["DESCRIPCION_POSICION"].ToString();
                                o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr1["ITEM"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Motor_Aeronave_PA.DESC_PROPULSION = dr1["DESC_PROPULSION"].ToString();
                                l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                            }
                        }

                        l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                        foreach (DataRow dr2 in ds.Tables[2].Rows)
                        {
                            if (Convert.ToInt32(dr2["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                            {

                                T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                                o_Genm_Helices_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr2["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr2["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Helices_PA.NUMERO_SERIE = dr2["NUMERO_SERIE"].ToString();
                                o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr2["DESCRIPCION_FABRICANTE"].ToString();
                                o_Genm_Helices_PA.DESCRIPCION_MODELO = dr2["DESCRIPCION_MODELO"].ToString();
                                o_Genm_Helices_PA.DESCRIPCION_POSICION = dr2["DESCRIPCION_POSICION"].ToString();
                                o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr2["ITEM"].ToString(), VariablesWeb.AuthKey);

                                l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                            }
                        }

                        l_Genm_Helicoptero_PA = new List<T_GENM_HELICOPTERO_PA>();

                        foreach (DataRow dr3 in ds.Tables[3].Rows)
                        {
                            if (Convert.ToInt32(dr3["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                            {
                                T_GENM_HELICOPTERO_PA o_Genm_Helicoptero_PA = new T_GENM_HELICOPTERO_PA();
                                o_Genm_Helicoptero_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr3["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Helicoptero_PA.XHELICOPTERO_PA = CShrapEncryption.EncryptString(dr3["ID_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Helicoptero_PA.DESCRIPCION_TIPO = dr3["DESC_TIPO_HELICOPTERO"].ToString();
                                o_Genm_Helicoptero_PA.DESCRIPCION_FABRICANTE = dr3["DESC_FABRICANTE"].ToString();
                                o_Genm_Helicoptero_PA.DESCRIPCION_MODELO = dr3["DESC_MODELO"].ToString();
                                o_Genm_Helicoptero_PA.NUMERO_SERIE = dr3["NUMERO_SERIE"].ToString();

                                l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                            }
                        }

                        l_Genm_Trenes_PA = new List<T_GENM_TRENES_PA>();

                        foreach (DataRow dr4 in ds.Tables[4].Rows)
                        {
                            if (Convert.ToInt32(dr4["ID_AERONAVE_PA"]) == Int_Id_Aeronave_PA)
                            {

                                T_GENM_TRENES_PA o_Genm_Trenes_PA = new T_GENM_TRENES_PA();
                                o_Genm_Trenes_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr4["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Trenes_PA.XTRENES_PA = CShrapEncryption.EncryptString(dr4["ID_TRENES_PA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Trenes_PA.DESCRIPCION_POSICION = dr4["DESCRIPCION_POSICION"].ToString();
                                o_Genm_Trenes_PA.DESCRIPCION_MODELO = dr4["DESCRIPCION_MODELO"].ToString();
                                o_Genm_Trenes_PA.DESCRIPCION_TIPO = dr4["DESC_TIPO_TRENES"].ToString();
                                o_Genm_Trenes_PA.NUMERO_PARTE = dr4["NUMERO_PARTE"].ToString();
                                o_Genm_Trenes_PA.NUMERO_SERIE = dr4["NUMERO_SERIE"].ToString();

                                l_Genm_Trenes_PA.Add(o_Genm_Trenes_PA);
                            }
                        }


                        l_Gend_Accidentes_PA = new List<T_GEND_ACCIDENTES_AEREO_PA>();

                        foreach (DataRow dr5 in ds.Tables[5].Rows)
                        {
                            if (Convert.ToInt32(dr5["CONTREGISTRO"]) == Int_Id_Contregistro)
                            {

                                T_GEND_ACCIDENTES_AEREO_PA o_Genm_Accidentes_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                                o_Genm_Accidentes_PA.CORRE = Convert.ToInt32(dr5["CORRE"].ToString());
                                o_Genm_Accidentes_PA.DESC_SITUACION = dr5["TIP_ACCIDENTE"].ToString();
                                o_Genm_Accidentes_PA.FEC_FINAL = dr5["FECHA"].ToString();
                                o_Genm_Accidentes_PA.XPAIS = dr5["NOM_PAIS"].ToString();
                                o_Genm_Accidentes_PA.UBIGEO = dr5["UBIGEO"].ToString();
                                o_Genm_Accidentes_PA.XLUGARTRAMO = dr5["DESC_TRAMO"].ToString();

                                o_Genm_Accidentes_PA.CANT_TRIP = Convert.ToInt32(dr5["CANT_TRIP"].ToString());
                                o_Genm_Accidentes_PA.CANT_PASJ = Convert.ToInt32(dr5["CANT_PASJ"].ToString());

                                l_Gend_Accidentes_PA.Add(o_Genm_Accidentes_PA);
                            }
                        }

                        o_Genm_Consulta_Info_PA.l_GENM_MOTOR_AERONAVE_PA = l_Genm_Motor_Aeronave_PA;
                        o_Genm_Consulta_Info_PA.l_GENM_HELICES_PA = l_Genm_Helices_PA;

                        o_Genm_Consulta_Info_PA.l_Genm_Helicoptero_PA = l_Genm_Helicoptero_PA;
                        o_Genm_Consulta_Info_PA.l_Genm_Trenes_PA = l_Genm_Trenes_PA;

                        o_Genm_Consulta_Info_PA.l_Gend_Accidentes_PA = l_Gend_Accidentes_PA;
                        l_Genm_Consulta_Info_PA.Add(o_Genm_Consulta_Info_PA);



                    }

                    cn.Close();

                    return l_Genm_Consulta_Info_PA;



                }
            }
        }

        public T_GENM_AERONAVE_PA prd_get_datos_aeronave(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_datos_aeronave", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                    o_GENM_AERONAVE_PA.FLAG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));
                    o_GENM_AERONAVE_PA.MESSAGE = cmd.Parameters[3].Value.ToString().Trim();

                    if (o_GENM_AERONAVE_PA.FLAG_RESULT)
                    {

                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            o_GENM_AERONAVE_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XFABRIMODEL = dr["DES_FABRICANTE"].ToString();
                            o_GENM_AERONAVE_PA.XDESMODELO = dr["DESC_MODELO"].ToString();
                            o_GENM_AERONAVE_PA.DESC_TIPO_AERONAVE = dr["DESC_TIPO_AERONAVE"].ToString();
                            o_GENM_AERONAVE_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                            o_GENM_AERONAVE_PA.PESOS_VACIO = Math.Round(Convert.ToDecimal(dr["PESO_BASICO_VACIO"]), 2);
                            o_GENM_AERONAVE_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                            o_GENM_AERONAVE_PA.XID_SITUACION = dr["DESC_SITUACION"].ToString();
                            o_GENM_AERONAVE_PA.XFECHA_CERTIFICADO = dr["STR_FECHA_CERT_VENC"].ToString();
                        }
                    }


                    return o_GENM_AERONAVE_PA;
                }
            }
        }

        public T_GENM_AERONAVE_PA prd_listar_matricula(string Id_Aeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_listar_matricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Aeronave.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                    o_GENM_AERONAVE_PA.FLAG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));
                    o_GENM_AERONAVE_PA.MESSAGE = cmd.Parameters[3].Value.ToString().Trim();

                    //if (o_GENM_AERONAVE_PA.FLAG_RESULT)
                    //{

                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            o_GENM_AERONAVE_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_AERONAVE_PA.XFABRIMODEL = DataUtil.ObjectToStringTryParse(dr["DES_FABRICANTE"].ToString());
                            o_GENM_AERONAVE_PA.XDESMODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"].ToString());
                            o_GENM_AERONAVE_PA.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"].ToString());
                            o_GENM_AERONAVE_PA.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"].ToString());
                            o_GENM_AERONAVE_PA.PESOS_VACIO = Math.Round(Convert.ToDecimal(dr["PESO_BASICO_VACIO"]), 2);
                            o_GENM_AERONAVE_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                            o_GENM_AERONAVE_PA.XID_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"].ToString());
                            o_GENM_AERONAVE_PA.XFECHA_CERTIFICADO = dr["STR_FECHA_CERT_VENC"].ToString();
                            o_GENM_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString();
                        }
                    //}


                    return o_GENM_AERONAVE_PA;
                }
            }
        }

        public T_GENM_AERONAVE_PA prd_listar_matricula_snsp(string Id_Aeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_listar_matricula_snsp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Aeronave.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_AERONAVE_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XFABRIMODEL = DataUtil.ObjectToStringTryParse(dr["DES_FABRICANTE"].ToString());
                        o_GENM_AERONAVE_PA.XDESMODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"].ToString());
                        o_GENM_AERONAVE_PA.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"].ToString());
                        o_GENM_AERONAVE_PA.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"].ToString());
                        o_GENM_AERONAVE_PA.PESOS_VACIO = Math.Round(Convert.ToDecimal(dr["PESO_BASICO_VACIO"]), 2);
                        o_GENM_AERONAVE_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                        o_GENM_AERONAVE_PA.XID_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"].ToString());
                        o_GENM_AERONAVE_PA.XFECHA_CERTIFICADO = dr["STR_FECHA_CERT_VENC"].ToString();
                        o_GENM_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString();
                        o_GENM_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_GENM_AERONAVE_PA.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                    }

                    return o_GENM_AERONAVE_PA;
                }
            }
        }

        public List<T_GENM_AERONAVE_PA> prd_lista_matricula_nav(string Id_PJ)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_lista_matricula_nav", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_PJ.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AERONAVE_PA> l_GENM_AERONAVE = new List<T_GENM_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AERONAVE_PA o_TGENM_AERONAVE = new T_GENM_AERONAVE_PA();
                        o_TGENM_AERONAVE.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_AERONAVE.MATRICULA = dr["MATRICULA"].ToString();
                        o_TGENM_AERONAVE.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        l_GENM_AERONAVE.Add(o_TGENM_AERONAVE);
                    }

                    cn.Close();
                    return l_GENM_AERONAVE;
                }
            }
        }
        public T_GENM_AERONAVE_PA prd_get_name_matricula(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_name_matricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Index).ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                        o_GENM_AERONAVE_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XTIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XFABRIMODEL = DataUtil.ObjectToStringTryParse(dr["DES_FABRICANTE"].ToString());
                        o_GENM_AERONAVE_PA.XDESMODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"].ToString());
                        o_GENM_AERONAVE_PA.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"].ToString());
                        o_GENM_AERONAVE_PA.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"].ToString());
                        o_GENM_AERONAVE_PA.PESOS_VACIO = Math.Round(Convert.ToDecimal(dr["PESO_BASICO_VACIO"]), 2);
                        o_GENM_AERONAVE_PA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_AERONAVE_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                        o_GENM_AERONAVE_PA.XID_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"].ToString());
                        o_GENM_AERONAVE_PA.XFECHA_CERTIFICADO = dr["STR_FECHA_CERT_VENC"].ToString();
                        o_GENM_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString();
                        o_GENM_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_GENM_AERONAVE_PA.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                    }

                    return o_GENM_AERONAVE_PA;
                }
            }
        }

        public T_GENM_AERONAVE_PA Prd_Obtener_Info_Aeronave(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.prd_InfoFast_Aeronave", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_InfoFast", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                        o_GENM_AERONAVE_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.MATRICULA = DataUtil.NullString(dr["MATRICULA"]);
                        o_GENM_AERONAVE_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_AERONAVE_PA.DESC_FABRICANTE = dr["DES_FABRICANTE"].ToString();
                        o_GENM_AERONAVE_PA.XDESMODELO = dr["DESC_MODELO"].ToString();
                        o_GENM_AERONAVE_PA.PESO_BASICO_VACIO = DataUtil.NullString(dr["PESO_BASICO_VACIO"]);
                        o_GENM_AERONAVE_PA.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(dr["ID_SITUACION_AERONAVE_PA"].ToString());
                        o_GENM_AERONAVE_PA.XTIPO_SITUACION = dr["DESC_SITUACION"].ToString();
                    }

                    return o_GENM_AERONAVE_PA;
                }
            }
        }
    }
}
