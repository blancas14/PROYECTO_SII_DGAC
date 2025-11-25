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
    public class T_GENM_DATOS_INSPECCION_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar la bandeja del inspector*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_bandeja_inspector(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_inspector", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string INSPECCIONESX = filtro_Inspeccion.Equals(string.Empty) == true ? "2" : filtro_Inspeccion.ToString().Trim();

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idusuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECCIONESX);
                    cmd.Parameters.Add("Out_Cur_BandejaInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_BANDEJA_INSPECTOR = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_BANDEJAINSPECTOR = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_BANDEJAINSPECTOR.XASIGINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XASIGINSPECTORPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XESTADOAERONAVE = dr["ESTADO_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XINSPECCION = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XDESCRIPINSPECCION = dr["DESCRIP_INSPECCION"].ToString().Trim();
                        l_GENM_BANDEJA_INSPECTOR.Add(o_TGENM_BANDEJAINSPECTOR);
                    }
                    
                    cn.Close();
                    return l_GENM_BANDEJA_INSPECTOR;
                }
            }
        }
        /*Permite listar los datos de inspeccion por el identificador del datos de inspeccion*/
        public T_GENM_DATOS_INSPECCION_PA prd_detalle_dat_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_dat_inspec_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDatosinspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XDATOSINSPECCIONPA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Datosinspeccionpa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DATOS_INSPECCION_PA obj_TGENM_INSPECCION_PA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_INSPECCION_PA = new T_GENM_DATOS_INSPECCION_PA();
                        obj_TGENM_INSPECCION_PA.ID_DATOS_INSPECCION_PA = 0;
                        obj_TGENM_INSPECCION_PA.XDATOSINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_DATOS_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECCION_PA.FECHA_INICIO_INSPEC = Convert.ToDateTime(dr["FECHA_INICIO_INSPEC"]);
                        obj_TGENM_INSPECCION_PA.FECHA_FIN_INSPEC = Convert.ToDateTime(dr["FECHA_FIN_INSPEC"]);
                        obj_TGENM_INSPECCION_PA.INFORME = dr["INFORME"].ToString().Trim();
                        obj_TGENM_INSPECCION_PA.FECHA_INFORME = Convert.ToDateTime(dr["FECHA_INFORME"]);
                        obj_TGENM_INSPECCION_PA.ID_LUGAR_INSP_PA = Convert.ToInt32(dr["ID_LUGAR_INSP_PA"]);                        
                        obj_TGENM_INSPECCION_PA.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECCION_PA.XESTADOINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ESTADO_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECCION_PA.FECHA_CERT_OTOR = Convert.ToDateTime(dr["FECHA_CERT_OTOR"]);
                        obj_TGENM_INSPECCION_PA.FECHA_CERT_VENC = Convert.ToDateTime(dr["FECHA_CERT_VENC"]);
                        obj_TGENM_INSPECCION_PA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGENM_INSPECCION_PA.FECHA_INSPECCION = Convert.ToDateTime(dr["FECHA_INSPECCION"]);
                        obj_TGENM_INSPECCION_PA.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECCION_PA.FECHA_INSCRIPCION = dr["FECHA_INSCRIPCION"].ToString().Trim();
                        obj_TGENM_INSPECCION_PA.XID_SITUACION_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_SITUACION_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECCION_PA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_INSPECCION_PA.FEC_VENC_PESO_BAL = DataUtil.ObjectToDateTime(dr["FEC_VENC_PESO_BAL"]);
                        obj_TGENM_INSPECCION_PA.FEC_VENC_ALTIMERO = DataUtil.ObjectToDateTime(dr["FEC_VENC_ALTIMERO"]);
                        obj_TGENM_INSPECCION_PA.FEC_VENC_COMP_MAG = DataUtil.ObjectToDateTime(dr["FEC_VENC_COMP_MAG"]);
                        obj_TGENM_INSPECCION_PA.FEC_VENC_VELOCIMETRO = DataUtil.ObjectToDateTime(dr["FEC_VENC_VELOCIMETRO"]);
                        obj_TGENM_INSPECCION_PA.FEC_VENC_ESTATICA = DataUtil.ObjectToDateTime(dr["FEC_VENC_ESTATICA"]);
                        obj_TGENM_INSPECCION_PA.FEC_VENC_ATC = DataUtil.ObjectToDateTime(dr["FEC_VENC_ATC"]);
                        obj_TGENM_INSPECCION_PA.OBS_REG_INSCRIP_ORLC = dr["OBS_REG_INSCRIP_ORLC"].ToString().Trim();

                        obj_TGENM_INSPECCION_PA.FEC_CANCELACION = dr["FEC_CANCELACION"].ToString().Trim();
                        obj_TGENM_INSPECCION_PA.DOC_CANCELACION = dr["DOC_CANCELACION"].ToString().Trim();
                        obj_TGENM_INSPECCION_PA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(),VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return obj_TGENM_INSPECCION_PA;

                }
            }
        }
        /*Permite insertar los datos de inspección*/
        public Dictionary<string, object> prd_inserta_dato_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_dato_inspec_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Idasiginspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECTORPA).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECTORPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XCONTREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idlugarinsppa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_LUGAR_INSP_PA;                    
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoinspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XESTADOINSPECCIONPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INICIO_INSPEC;
                    cmd.Parameters.Add("In_Fec_Fin_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_FIN_INSPEC;
                    cmd.Parameters.Add("In_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.INFORME == null ? "" : o_TGENM_DATOSINSPECCIONPA.INFORME.ToUpper();
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INFORME;
                    cmd.Parameters.Add("In_Fec_Cert_Otor", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_OTOR;
                    cmd.Parameters.Add("In_Fec_Cert_Venc", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_VENC;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBSERVACION == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Fec_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Idlugartramo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XLUGARTRAMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_DATOSINSPECCIONPA.FECHA_INSCRIPCION).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSINSPECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Situacion_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_SITUACION_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Reg_Inscrip_Orlc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC.ToUpper();
                    cmd.Parameters.Add("In_Fec_Venc_Peso_Bal", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_PESO_BAL);
                    cmd.Parameters.Add("In_Fec_Venc_Altimero", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ALTIMERO);
                    cmd.Parameters.Add("In_Fec_Venc_Comp_Mag", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_COMP_MAG);
                    cmd.Parameters.Add("In_Fec_Venc_Velocimetro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_VELOCIMETRO);
                    cmd.Parameters.Add("In_Fec_Venc_Estatica", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ESTATICA);
                    cmd.Parameters.Add("In_Fec_Venc_Atc", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ATC);
                    cmd.Parameters.Add("In_Id_Asig_Inspeccion_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECCIONPA, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[21].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[22].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_dato_obs_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_dato_obs_inspec_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idasiginspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECTORPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XCONTREGISTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVEPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idlugarinsppa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_LUGAR_INSP_PA;
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoinspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XESTADOINSPECCIONPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INICIO_INSPEC;
                    cmd.Parameters.Add("In_Fec_Fin_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_FIN_INSPEC;
                    cmd.Parameters.Add("In_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.INFORME.ToUpper();
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INFORME;
                    cmd.Parameters.Add("In_Fec_Cert_Otor", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_OTOR;
                    cmd.Parameters.Add("In_Fec_Cert_Venc", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_VENC;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Fec_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Idlugartramo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XLUGARTRAMO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_DATOSINSPECCIONPA.FECHA_INSCRIPCION).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSINSPECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[21].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[22].Value.ToString().Trim());

                    return result;

                }
            }
        }
        /*Permite listar las informaciones por inspeccionar*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_informacion_inspec()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_informacion_inspec", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idusuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("Out_Cur_InformacionINSPEC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_INFORMACION_INSPECTOR = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_INFORMACIONINSPECTOR = new T_GENM_DATOS_INSPECCION_PA();
                        o_TGENM_INFORMACIONINSPECTOR.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_INFORMACIONINSPECTOR.XCOUNT = Convert.ToInt32(dr["NRO_REGISTROS"]);
                        l_GENM_INFORMACION_INSPECTOR.Add(o_TGENM_INFORMACIONINSPECTOR);
                    }

                    cn.Close();
                    return l_GENM_INFORMACION_INSPECTOR;
                }
            }
        }
        /*Permite devolver los datos de la aeronave*/
        public Dictionary<string, object> prd_devolver_aeronave(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_devolver_aeronave", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Aeronavepabandeja", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVE_PA_BANDEJA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSINSPECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_ACT;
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
        /*Permite obtener los datos de inspección*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_dat_inspec_pa(string XCONTAREGISTRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_dat_inspec_pa", cn))
                {
                   
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCONTAREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datosinspecpa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_INSPECCION = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCION = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_DATOSINSPECCION.XCOUNT = Convert.ToInt32(dr["REGISTRO"]);
                        o_TGENM_DATOSINSPECCION.XDATOSINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_DATOS_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.INFORME = dr["INFORME"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.FECHA_INFORME = Convert.ToDateTime(dr["FECHA_INFORME"]);
                        o_TGENM_DATOSINSPECCION.PAIS = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.FECHA_CERT_OTOR = Convert.ToDateTime(dr["FECHA_CERT_OTOR"]);
                        o_TGENM_DATOSINSPECCION.FECHA_CERT_VENC = Convert.ToDateTime(dr["FECHA_CERT_VENC"]);
                        o_TGENM_DATOSINSPECCION.XESTADOINSPECCIONPA = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.FECHA_INSPECCION = Convert.ToDateTime(dr["FECHA_INSPECCION"]);
                        o_TGENM_DATOSINSPECCION.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.FECHA_INSCRIPCION = dr["FECHA_INSCRIPCION"].ToString();
                        o_TGENM_DATOSINSPECCION.XASIGINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_DATOS_INSPECCION.Add(o_TGENM_DATOSINSPECCION);
                    }

                    cn.Close();
                    return l_GENM_DATOS_INSPECCION;
                }
            }
        }

        public List<T_GENM_DATOS_INSPECCION_PA> prd_sel_dato_aeroanve(string XAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_dato_aeroanve", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datos_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_AERONAVE = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSAERONAVE = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_DATOSAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.XFABRIMODEL = dr["FABRI_MODE"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSAERONAVE.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GENM_DATOS_AERONAVE.Add(o_TGENM_DATOSAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_DATOS_AERONAVE;
                }
            }
        }
        /*Permite devolver la aeronave*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_devolver_aeronavepa(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_devolver_aeronavepa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_DevolverAeronavepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DEVOLVER_AERONAVE = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_DEVOLVER_AERONAVE = new T_GENM_DATOS_INSPECCION_PA();
                        o_TGENM_DEVOLVER_AERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_DEVOLVER_AERONAVE.XCOUNT = Convert.ToInt32(dr["NRO_REGISTROS"]);
                        l_GENM_DEVOLVER_AERONAVE.Add(o_TGENM_DEVOLVER_AERONAVE);
                    }

                    cn.Close();
                    return l_GENM_DEVOLVER_AERONAVE;
                }
            }
        }
        /*Permite obtener los datos de la aeronave*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_sel_dato_aeronave(string XAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_dato_aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datos_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_AERONAVE = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSAERONAVE = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_DATOSAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.XFABRIMODEL = dr["FABRI_MODE"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSAERONAVE.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GENM_DATOS_AERONAVE.Add(o_TGENM_DATOSAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_DATOS_AERONAVE;
                }
            }
        }
        /*Permite paginar la bandeja del inspector*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_bandeja_inspectores(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Inspeccion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_inspectores", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string INSPECCIONESX = filtro_Inspeccion.Equals(string.Empty) == true ? "2" : filtro_Inspeccion.ToString().Trim();
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idusuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECCIONESX);
                    cmd.Parameters.Add("Out_Cur_BandejaInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_BANDEJA_INSPECTOR = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_BANDEJAINSPECTOR = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_BANDEJAINSPECTOR.XASIGINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XASIGINSPECTORPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XDESRAP = dr["RAP"].ToString().Trim();                        
                        o_TGENM_BANDEJAINSPECTOR.XESTADOAERONAVE = dr["ESTADO_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XINSPECCION = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XDESCRIPINSPECCION = dr["DESCRIP_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        l_GENM_BANDEJA_INSPECTOR.Add(o_TGENM_BANDEJAINSPECTOR);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA_INSPECTOR;
                }
            }
        }
        /*Permite actualizar las aeronaves que tengan certificado*/
        public Dictionary<string, object> prd_actualiza_certificado_aero(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_certificado_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVEPA.Trim(), VariablesWeb.AuthKey));                    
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

        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_bandeja_inspec_padm(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Inspeccion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_inspec_padm", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string INSPECCIONESX = filtro_Inspeccion.Equals(string.Empty) == true ? "2" : filtro_Inspeccion.ToString().Trim();
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(INSPECCIONESX);
                    cmd.Parameters.Add("Out_Cur_BandejaInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_BANDEJA_INSPECTOR = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_BANDEJAINSPECTOR = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_BANDEJAINSPECTOR.XASIGINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_BANDEJAINSPECTOR.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XESTADOAERONAVE = dr["ESTADO_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAINSPECTOR.XINSPECCION = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.XDESCRIPINSPECCION = dr["DESCRIP_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJAINSPECTOR.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJA_INSPECTOR.Add(o_TGENM_BANDEJAINSPECTOR);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA_INSPECTOR;
                }
            }
        }

        public Dictionary<string, object> prd_update_dato_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_update_dato_inspec_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Datos_Inspeccion_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XDATOSINSPECCIONPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XCONTREGISTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVEPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idlugarinsppa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_LUGAR_INSP_PA;
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoinspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XESTADOINSPECCIONPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INICIO_INSPEC;
                    cmd.Parameters.Add("In_Fec_Fin_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_FIN_INSPEC;
                    cmd.Parameters.Add("In_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.INFORME == null ? "" : o_TGENM_DATOSINSPECCIONPA.INFORME.ToUpper();
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INFORME;
                    cmd.Parameters.Add("In_Fec_Cert_Otor", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_OTOR;
                    cmd.Parameters.Add("In_Fec_Cert_Venc", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_VENC;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBSERVACION == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Fec_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Idlugartramo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XLUGARTRAMO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_DATOSINSPECCIONPA.FECHA_INSCRIPCION).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSINSPECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Situacion_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_SITUACION_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Reg_Inscrip_Orlc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC.ToUpper();
                    cmd.Parameters.Add("In_Fec_Venc_Peso_Bal", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_PESO_BAL);
                    cmd.Parameters.Add("In_Fec_Venc_Altimero", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ALTIMERO);
                    cmd.Parameters.Add("In_Fec_Venc_Comp_Mag", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_COMP_MAG);
                    cmd.Parameters.Add("In_Fec_Venc_Velocimetro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_VELOCIMETRO);
                    cmd.Parameters.Add("In_Fec_Venc_Estatica", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ESTATICA);
                    cmd.Parameters.Add("In_Fec_Venc_Atc", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ATC);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fec_Cancelacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.FEC_CANCELACION);
                    cmd.Parameters.Add("In_Doc_Cancelacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.DOC_CANCELACION;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_obs_inspec_padm(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_obs_inspec_padm", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idasiginspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECTORPA).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECTORPA, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XCONTREGISTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVEPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idlugarinsppa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_LUGAR_INSP_PA;
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoinspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XESTADOINSPECCIONPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INICIO_INSPEC;
                    cmd.Parameters.Add("In_Fec_Fin_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_FIN_INSPEC;
                    cmd.Parameters.Add("In_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.INFORME == null ? "" :o_TGENM_DATOSINSPECCIONPA.INFORME.ToUpper();
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INFORME;
                    cmd.Parameters.Add("In_Fec_Cert_Otor", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_OTOR;
                    cmd.Parameters.Add("In_Fec_Cert_Venc", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_VENC;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBSERVACION == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Fec_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Idlugartramo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XLUGARTRAMO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_DATOSINSPECCIONPA.FECHA_INSCRIPCION).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSINSPECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Situacion_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_SITUACION_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Reg_Inscrip_Orlc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC.ToUpper();
                    cmd.Parameters.Add("In_Fec_Venc_Peso_Bal", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_PESO_BAL);
                    cmd.Parameters.Add("In_Fec_Venc_Altimero", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ALTIMERO);
                    cmd.Parameters.Add("In_Fec_Venc_Comp_Mag", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_COMP_MAG);
                    cmd.Parameters.Add("In_Fec_Venc_Velocimetro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_VELOCIMETRO);
                    cmd.Parameters.Add("In_Fec_Venc_Estatica", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ESTATICA);
                    cmd.Parameters.Add("In_Fec_Venc_Atc", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ATC);
                    cmd.Parameters.Add("In_Id_Asig_Inspeccion_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XASIGINSPECCIONPA, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Fec_Cancelacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.FEC_CANCELACION);
                    cmd.Parameters.Add("In_Doc_Cancelacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.DOC_CANCELACION;



                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[21].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[22].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_update_obs_inspec_padm(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_update_obs_inspec_padm", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Datos_Inspeccion_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XDATOSINSPECCIONPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XCONTREGISTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XAERONAVEPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idlugarinsppa", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_LUGAR_INSP_PA;
                    cmd.Parameters.Add("In_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idestadoinspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XESTADOINSPECCIONPA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INICIO_INSPEC;
                    cmd.Parameters.Add("In_Fec_Fin_Inspec", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_FIN_INSPEC;
                    cmd.Parameters.Add("In_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.INFORME == null ? ""  :o_TGENM_DATOSINSPECCIONPA.INFORME.ToUpper();
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INFORME;
                    cmd.Parameters.Add("In_Fec_Cert_Otor", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_OTOR;
                    cmd.Parameters.Add("In_Fec_Cert_Venc", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_VENC;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBSERVACION==null ? "" : o_TGENM_DATOSINSPECCIONPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Fec_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Idlugartramo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XLUGARTRAMO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inscripcion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_DATOSINSPECCIONPA.FECHA_INSCRIPCION).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSINSPECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Situacion_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_SITUACION_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_DATOSINSPECCIONPA.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Reg_Inscrip_Orlc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC == null ? "" : o_TGENM_DATOSINSPECCIONPA.OBS_REG_INSCRIP_ORLC.ToUpper();
                    cmd.Parameters.Add("In_Fec_Venc_Peso_Bal", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_PESO_BAL);
                    cmd.Parameters.Add("In_Fec_Venc_Altimero", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ALTIMERO);
                    cmd.Parameters.Add("In_Fec_Venc_Comp_Mag", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_COMP_MAG);
                    cmd.Parameters.Add("In_Fec_Venc_Velocimetro", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_VELOCIMETRO);
                    cmd.Parameters.Add("In_Fec_Venc_Estatica", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ESTATICA);
                    cmd.Parameters.Add("In_Fec_Venc_Atc", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.XFEC_VENC_ATC);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fec_Cancelacion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_DATOSINSPECCIONPA.FEC_CANCELACION);
                    cmd.Parameters.Add("In_Doc_Cancelacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSINSPECCIONPA.DOC_CANCELACION;



                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> Prd_Delete_Inspeccion(T_GENM_DATOS_INSPECCION_PA o_T_GENM_DATOS_INSPECCION_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Delete_Inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_DATOS_INSPECCION_PA.XDATOSINSPECCIONPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_DATOS_INSPECCION_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_DATOS_INSPECCION_PA.FEC_ACT;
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

        public T_GENM_AERONAVE_PA prd_Get_InfoHistorica_Aeronave(T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_Get_InfoHistorica_Aeronave", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_AERONAVE_PA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_HAeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_AERONAVE_PA obj_GENM_AERONAVE_PA = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
                        obj_GENM_AERONAVE_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj_GENM_AERONAVE_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_GENM_AERONAVE_PA;

                }
            }
        }

        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_dat_inspec_pa2(string XCONTAREGISTRO, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_dat_inspec_pa2", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCONTAREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datosinspecpa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_INSPECCION = new List<T_GENM_DATOS_INSPECCION_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCION = new T_GENM_DATOS_INSPECCION_PA();

                        o_TGENM_DATOSINSPECCION.XCOUNT = Convert.ToInt32(dr["REGISTRO"]);
                        o_TGENM_DATOSINSPECCION.XDATOSINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_DATOS_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.INFORME = dr["INFORME"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.FECHA_INFORME = Convert.ToDateTime(dr["FECHA_INFORME"]);
                        o_TGENM_DATOSINSPECCION.PAIS = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.FECHA_CERT_OTOR = Convert.ToDateTime(dr["FECHA_CERT_OTOR"]);
                        o_TGENM_DATOSINSPECCION.FECHA_CERT_VENC = Convert.ToDateTime(dr["FECHA_CERT_VENC"]);
                        o_TGENM_DATOSINSPECCION.XESTADOINSPECCIONPA = dr["ESTADO_INSPECCION"].ToString().Trim();
                        o_TGENM_DATOSINSPECCION.FECHA_INSPECCION = Convert.ToDateTime(dr["FECHA_INSPECCION"]);
                        o_TGENM_DATOSINSPECCION.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.FECHA_INSCRIPCION = dr["FECHA_INSCRIPCION"].ToString();
                        o_TGENM_DATOSINSPECCION.XASIGINSPECCIONPA = CShrapEncryption.EncryptString(dr["ID_ASIG_INSPECCION_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DATOSINSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_DATOS_INSPECCION.Add(o_TGENM_DATOSINSPECCION);
                    }

                    cn.Close();
                    return l_GENM_DATOS_INSPECCION;
                }
            }
        }

    }
}
