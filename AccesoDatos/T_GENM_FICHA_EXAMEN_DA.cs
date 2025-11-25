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
    public class T_GENM_FICHA_EXAMEN_DA : BaseConexion
    {
        public T_GENM_FICHA_EXAMEN Prd_Get_Datos(int Id_Ficha_Examen, int Id_Pers_Jur_Centro_Med)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_GET_DATOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Ficha", OracleDbType.Char, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ficha_Examen);
                    cmd.Parameters.Add("In_Id_Pers_Jur_Centro_Med", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Pers_Jur_Centro_Med);
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Civil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Sexo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito_Domicilio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fisico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Color_Pelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Color_Ojos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Clase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Especialidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Est_Paciente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Adverbio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Enfermedad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Resul_Exam_Opc_1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Resul_Exam_Opc_2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Control_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Medico_Evaluador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Medico_Exa_Esp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Diente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Restriccion_Medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Sangre", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parentesco", OracleDbType.RefCursor).Direction = ParameterDirection.Output;      
                    cmd.Parameters.Add("Out_Cur_Item_Eval_Clinica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Diente_Paciente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ficha_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Clinica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_FICHA_EXAMEN o_GENM_FICHA_EXAMEN = new T_GENM_FICHA_EXAMEN();
                    T_GENM_EVALUACION_CLINICA o_GENM_EVALUACION_CLINICA = new T_GENM_EVALUACION_CLINICA();
                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    List<T_MAE_NACIONALIDAD> l_MAE_NACIONALIDAD = new List<T_MAE_NACIONALIDAD>();
                    List<T_MAE_TIPO_ESTADO_CIVIL> l_MAE_TIPO_ESTADO_CIVIL = new List<T_MAE_TIPO_ESTADO_CIVIL>();
                    List<T_MAE_TIPO_GENERO> l_MAE_TIPO_GENERO = new List<T_MAE_TIPO_GENERO>();
                    List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO = new List<T_GENM_DEPARTAMENTO>();
                    List<T_GENM_DISTRITO> l_GENM_DISTRITO = new List<T_GENM_DISTRITO>();
                    List<T_GENM_DISTRITO> l_GENM_DISTRITO_DOMICILIO = new List<T_GENM_DISTRITO>();
                    List<T_MAE_TIPO_FISICO> l_MAE_TIPO_FISICO = new List<T_MAE_TIPO_FISICO>();
                    List<T_MAE_COLOR_CABELLO> l_MAE_COLOR_CABELLO = new List<T_MAE_COLOR_CABELLO>();
                    List<T_MAE_COLOR_OJO> l_MAE_COLOR_OJO = new List<T_MAE_COLOR_OJO>();
                    List<T_MAE_TIPO_MOTIVO_EVA_LIC> l_MAE_TIPO_MOTIVO_EVA_LIC = new List<T_MAE_TIPO_MOTIVO_EVA_LIC>();
                    List<T_MAE_TIPO_CLASE> l_MAE_TIPO_CLASE = new List<T_MAE_TIPO_CLASE>();
                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();
                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    List<T_MAE_ESTADO_PACIENTE> l_MAE_ESTADO_PACIENTE = new List<T_MAE_ESTADO_PACIENTE>();
                    List<T_MAE_ADVERBIO> l_MAE_ADVERBIO = new List<T_MAE_ADVERBIO>();
                    List<T_MAE_ENFERMEDAD> l_MAE_ENFERMEDAD = new List<T_MAE_ENFERMEDAD>();
                    List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new List<T_GENM_PROVINCIA>();
                    List<T_MAE_TIPO_RESULTADO_EXAMEN> l_MAE_TIPO_RESULTADO_EXAMEN_OPC1 = new List<T_MAE_TIPO_RESULTADO_EXAMEN>();
                    List<T_MAE_TIPO_RESULTADO_EXAMEN> l_MAE_TIPO_RESULTADO_EXAMEN_OPC2 = new List<T_MAE_TIPO_RESULTADO_EXAMEN>();
                    List<T_MAE_TIPO_CONTROL_MEDICO> l_MAE_TIPO_CONTROL_MEDICO = new List<T_MAE_TIPO_CONTROL_MEDICO>();
                    List<T_MAE_MEDICO> l_MAE_MEDICO_EVALUADOR = new List<T_MAE_MEDICO>();
                    List<T_MAE_MEDICO> l_MAE_MEDICO_EXA_ESP = new List<T_MAE_MEDICO>();
                    List<T_MAE_ESTADO_DIENTE> l_MAE_ESTADO_DIENTE = new List<T_MAE_ESTADO_DIENTE>();
                    List<T_MAE_TIPO_SANGRE> l_MAE_TIPO_SANGRE = new List<T_MAE_TIPO_SANGRE>();
                    List<T_MAE_RESTRICCION_MEDICA> l_MAE_RESTRICCION_MEDICA = new List<T_MAE_RESTRICCION_MEDICA>();
                    List<T_GEND_FAMILIA_CLINICA> l_GEND_FAMILIA_CLINICA = new List<T_GEND_FAMILIA_CLINICA>();
                    List<T_GEND_ITEM_EVAL_CLINICA_FICHA> l_GEND_ITEM_EVAL_CLINICA_FICHA = new List<T_GEND_ITEM_EVAL_CLINICA_FICHA>();
                    List<T_GEND_DIENTE_PACIENTE> l_GEND_DIENTE_PACIENTE = new List<T_GEND_DIENTE_PACIENTE>();
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_FICHA_EXAMEN.FLG_FICHA_EXAMEN = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_NACIONALIDAD o_MAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                        o_MAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_NACIONALIDAD.ID_NACIONALIDAD = Convert.ToInt32(dr["ID_NACIONALIDAD"]);
                        o_MAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_NACIONALIDAD.Add(o_MAE_NACIONALIDAD);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_ESTADO_CIVIL o_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL();
                        o_MAE_TIPO_ESTADO_CIVIL.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_ESTADO_CIVIL.ID_TIPO_ESTADO_CIVIL = Convert.ToInt32(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_MAE_TIPO_ESTADO_CIVIL.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_ESTADO_CIVIL.Add(o_MAE_TIPO_ESTADO_CIVIL);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_GENERO o_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO();
                        o_MAE_TIPO_GENERO.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_GENERO.ID_TIPO_GENERO = Convert.ToInt32(dr["ID_TIPO_GENERO"]);
                        o_MAE_TIPO_GENERO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_GENERO.Add(o_MAE_TIPO_GENERO);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_GENM_DEPARTAMENTO = new T_GENM_DEPARTAMENTO();
                        o_GENM_DEPARTAMENTO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DEPARTAMENTO.ID_DEPARTAMENTO = Convert.ToInt32(dr["ID_DEPARTAMENTO"]);
                        o_GENM_DEPARTAMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_GENM_DEPARTAMENTO.Add(o_GENM_DEPARTAMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DISTRITO o_GENM_DISTRITO = new T_GENM_DISTRITO();
                        o_GENM_DISTRITO.XID_CDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DISTRITO.ID_DISTRITO = Convert.ToInt32(dr["ID_DISTRITO"]);
                        o_GENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_GENM_DISTRITO.Add(o_GENM_DISTRITO);
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_DISTRITO o_GENM_DISTRITO = new T_GENM_DISTRITO();
                        o_GENM_DISTRITO.XID_CDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DISTRITO.ID_DISTRITO = Convert.ToInt32(dr["ID_DISTRITO"]);
                        o_GENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_GENM_DISTRITO_DOMICILIO.Add(o_GENM_DISTRITO);
                    }

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_TIPO_FISICO o_MAE_TIPO_FISICO = new T_MAE_TIPO_FISICO();
                        o_MAE_TIPO_FISICO.XID_TIPO_FISICO = CShrapEncryption.EncryptString(dr["ID_TIPO_FISICO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_FISICO.ID_TIPO_FISICO = Convert.ToInt32(dr["ID_TIPO_FISICO"]);
                        o_MAE_TIPO_FISICO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_FISICO.Add(o_MAE_TIPO_FISICO);
                    }

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_COLOR_CABELLO o_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                        o_MAE_COLOR_CABELLO.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_COLOR_CABELLO.ID_COLOR_CABELLO = Convert.ToInt32(dr["ID_COLOR_CABELLO"]);
                        o_MAE_COLOR_CABELLO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_COLOR_CABELLO.Add(o_MAE_COLOR_CABELLO);
                    }

                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_COLOR_OJO o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                        o_MAE_COLOR_OJO.XID_COLOR_OJO = CShrapEncryption.EncryptString(dr["ID_COLOR_OJOS"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_COLOR_OJO.ID_COLOR_OJO = Convert.ToInt32(dr["ID_COLOR_OJOS"]);
                        o_MAE_COLOR_OJO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_COLOR_OJO.Add(o_MAE_COLOR_OJO);
                    }

                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_MOTIVO_EVA_LIC o_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();
                        o_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_MOTIVO_EVA_LIC.ID_TIPO_MOTIVO_EVA_LIC = Convert.ToInt32(dr["ID_TIPO_MOTIVO_EVA_LIC"]);
                        o_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_MOTIVO_EVA_LIC.Add(o_MAE_TIPO_MOTIVO_EVA_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                        o_MAE_TIPO_CLASE.XID_TIPO_CLASE = CShrapEncryption.EncryptString(dr["ID_TIPO_CLASE"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_CLASE.ID_TIPO_CLASE = Convert.ToInt32(dr["ID_TIPO_CLASE"]);
                        o_MAE_TIPO_CLASE.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_CLASE.Add(o_MAE_TIPO_CLASE);
                    }

                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_LICENCIA.ID_TIPO_LICENCIA = Convert.ToInt32(dr["ID_TIPO_LICENCIA"]);
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        l_MAE_TIPO_LICENCIA.Add(o_MAE_TIPO_LICENCIA);
                    }

                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        l_GENM_PERSONA_JURIDICA.Add(o_GENM_PERSONA_JURIDICA);
                    }

                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_MAE_ESTADO_PACIENTE o_MAE_ESTADO_PACIENTE = new T_MAE_ESTADO_PACIENTE();
                        o_MAE_ESTADO_PACIENTE.XID_ESTADO_PACIENTE = CShrapEncryption.EncryptString(dr["ID_ESTADO_PACIENTE"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ESTADO_PACIENTE.ID_ESTADO_PACIENTE = Convert.ToInt32(dr["ID_ESTADO_PACIENTE"]);
                        o_MAE_ESTADO_PACIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_ESTADO_PACIENTE.Add(o_MAE_ESTADO_PACIENTE);
                    }

                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_MAE_ADVERBIO o_MAE_ADVERBIO = new T_MAE_ADVERBIO();
                        o_MAE_ADVERBIO.XID_ADVERBIO = CShrapEncryption.EncryptString(dr["ID_ADVERBIO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ADVERBIO.ID_ADVERBIO = Convert.ToInt32(dr["ID_ADVERBIO"]);
                        o_MAE_ADVERBIO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_ADVERBIO.Add(o_MAE_ADVERBIO);
                    }

                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_MAE_ENFERMEDAD o_MAE_ENFERMEDAD = new T_MAE_ENFERMEDAD();
                        o_MAE_ENFERMEDAD.XID_ENFERMEDAD = CShrapEncryption.EncryptString(dr["ID_ENFERMEDAD"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ENFERMEDAD.ID_ENFERMEDAD = DataUtil.ObjectToIntTryParse(dr["ID_ENFERMEDAD"]);
                        o_MAE_ENFERMEDAD.ID_ADVERBIO = DataUtil.ObjectToIntTryParse(dr["ID_ADVERBIO"]);
                        o_MAE_ENFERMEDAD.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_MAE_ENFERMEDAD.XID_ENFERMEDAD_FICHA = DataUtil.ObjectToStringTryParse(dr["ID_ENFERMEDAD_FICHA"]).Equals(string.Empty) ? "" :  CShrapEncryption.EncryptString(dr["ID_ENFERMEDAD_FICHA"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ENFERMEDAD.XID_ADVERBIO = DataUtil.ObjectToStringTryParse(dr["ID_ADVERBIO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_ADVERBIO"].ToString(), VariablesWeb.AuthKey);
                        l_MAE_ENFERMEDAD.Add(o_MAE_ENFERMEDAD);
                    }

                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_PROVINCIA o_GENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_GENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PROVINCIA.ID_PROVINCIA = Convert.ToInt32(dr["ID_PROVINCIA"]);
                        o_GENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_GENM_PROVINCIA.Add(o_GENM_PROVINCIA);
                    }

                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_TIPO_RESULTADO_EXAMEN o_MAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN();
                        o_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO_EXAMEN"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_RESULTADO_EXAMEN.ID_TIPO_RESULTADO_EXAMEN = Convert.ToInt32(dr["ID_TIPO_RESULTADO_EXAMEN"]);
                        o_MAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_RESULTADO_EXAMEN_OPC1.Add(o_MAE_TIPO_RESULTADO_EXAMEN);
                    }

                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_RESULTADO_EXAMEN o_MAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN();
                        o_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO_EXAMEN"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_RESULTADO_EXAMEN.ID_TIPO_RESULTADO_EXAMEN = Convert.ToInt32(dr["ID_TIPO_RESULTADO_EXAMEN"]);
                        o_MAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_RESULTADO_EXAMEN_OPC2.Add(o_MAE_TIPO_RESULTADO_EXAMEN);
                    }

                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CONTROL_MEDICO o_MAE_TIPO_CONTROL_MEDICO = new T_MAE_TIPO_CONTROL_MEDICO();
                        o_MAE_TIPO_CONTROL_MEDICO.XID_TIPO_CONTROL_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTROL_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_CONTROL_MEDICO.ID_TIPO_CONTROL_MEDICO = Convert.ToInt32(dr["ID_TIPO_CONTROL_MEDICO"]);
                        o_MAE_TIPO_CONTROL_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_CONTROL_MEDICO.Add(o_MAE_TIPO_CONTROL_MEDICO);
                    }

                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_MAE_MEDICO o_MAE_MEDICO = new T_MAE_MEDICO();
                        o_MAE_MEDICO.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO_EVALUADOR"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_MEDICO.ID_MEDICO = Convert.ToInt32(dr["ID_MEDICO_EVALUADOR"]);
                        o_MAE_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_MEDICO_EVALUADOR.Add(o_MAE_MEDICO);
                    }

                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_MAE_MEDICO o_MAE_MEDICO = new T_MAE_MEDICO();
                        o_MAE_MEDICO.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO_EXA_ESP"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_MEDICO.ID_MEDICO = Convert.ToInt32(dr["ID_MEDICO_EXA_ESP"]);
                        o_MAE_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_MEDICO_EXA_ESP.Add(o_MAE_MEDICO);
                    }

                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_ESTADO_DIENTE o_MAE_ESTADO_DIENTE = new T_MAE_ESTADO_DIENTE();
                        o_MAE_ESTADO_DIENTE.XID_ESTADO_DIENTE = CShrapEncryption.EncryptString(dr["ID_ESTADO_DIENTE"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ESTADO_DIENTE.ID_ESTADO_DIENTE = Convert.ToInt32(dr["ID_ESTADO_DIENTE"]);
                        o_MAE_ESTADO_DIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_ESTADO_DIENTE.Add(o_MAE_ESTADO_DIENTE);
                    }

                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_RESTRICCION_MEDICA o_MAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA();
                        o_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA = CShrapEncryption.EncryptString(dr["ID_RESTRICCION_MEDICA"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_RESTRICCION_MEDICA.ID_RESTRICCION_MEDICA = Convert.ToInt32(dr["ID_RESTRICCION_MEDICA"]);
                        o_MAE_RESTRICCION_MEDICA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_RESTRICCION_MEDICA.Add(o_MAE_RESTRICCION_MEDICA);
                    }

                    foreach (DataRow dr in ds.Tables[25].Rows)
                    {
                        T_MAE_TIPO_SANGRE o_MAE_TIPO_SANGRE = new T_MAE_TIPO_SANGRE();
                        o_MAE_TIPO_SANGRE.XID_TIPO_SANGRE = CShrapEncryption.EncryptString(dr["ID_TIPO_SANGRE"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_SANGRE.ID_TIPO_SANGRE = Convert.ToInt32(dr["ID_TIPO_SANGRE"]);
                        o_MAE_TIPO_SANGRE.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_TIPO_SANGRE.Add(o_MAE_TIPO_SANGRE);
                    }
                                        
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GEND_FAMILIA_CLINICA o_GEND_FAMILIA_CLINICA = new T_GEND_FAMILIA_CLINICA();
                        o_GEND_FAMILIA_CLINICA.ID_PARENTESCO = DataUtil.ObjectToIntTryParse(dr["ID_PARENTESCO"]);
                        o_GEND_FAMILIA_CLINICA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GEND_FAMILIA_CLINICA.ID_ESTADO_PACIENTE = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PACIENTE"]);
                        o_GEND_FAMILIA_CLINICA.XID_ESTADO_PACIENTE = DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PACIENTE"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_ESTADO_PACIENTE"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.XASMA_ALERGIA = DataUtil.ObjectToStringTryParse(dr["ASMA_ALERGIA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ASMA_ALERGIA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.XCANCER = DataUtil.ObjectToStringTryParse(dr["CANCER"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["CANCER"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.XDIABETES = DataUtil.ObjectToStringTryParse(dr["DIABETES"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["DIABETES"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.XCARDIACA = DataUtil.ObjectToStringTryParse(dr["CARDIACA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["CARDIACA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.XDIGESTIVA = DataUtil.ObjectToStringTryParse(dr["DIGESTIVA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["DIGESTIVA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.XRENAL = DataUtil.ObjectToStringTryParse(dr["RENAL"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["RENAL"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_FAMILIA_CLINICA.ASMA_ALERGIA = DataUtil.ObjectToIntTryParse(dr["ASMA_ALERGIA"]);
                        o_GEND_FAMILIA_CLINICA.CANCER = DataUtil.ObjectToIntTryParse(dr["CANCER"]);
                        o_GEND_FAMILIA_CLINICA.DIABETES = DataUtil.ObjectToIntTryParse(dr["DIABETES"]);
                        o_GEND_FAMILIA_CLINICA.CARDIACA = DataUtil.ObjectToIntTryParse(dr["CARDIACA"]);
                        o_GEND_FAMILIA_CLINICA.DIGESTIVA = DataUtil.ObjectToIntTryParse(dr["DIGESTIVA"]);
                        o_GEND_FAMILIA_CLINICA.RENAL = DataUtil.ObjectToIntTryParse(dr["RENAL"]);
                        l_GEND_FAMILIA_CLINICA.Add(o_GEND_FAMILIA_CLINICA);
                    }

                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_ITEM_EVAL_CLINICA_FICHA o_GEND_ITEM_EVAL_CLINICA_FICHA = new T_GEND_ITEM_EVAL_CLINICA_FICHA();
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.ID_ITEM_EVALUACION_CLINICA = DataUtil.ObjectToIntTryParse(dr["ID_ITEM_EVALUACION_CLINICA"]);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.ID_TIPO_RESULTADO_EXAMEN = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_RESULTADO_EXAMEN"]);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.XID_TIPO_RESULTADO_EXAMEN = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_RESULTADO_EXAMEN"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO_EXAMEN"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.OBSERVACIONES = dr["OBSERVACIONES"].ToString();
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.ID_TIPO_CONTROL_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONTROL_MEDICO"]);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.XID_TIPO_CONTROL_MEDICO = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_CONTROL_MEDICO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_CONTROL_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.ID_MEDICO_EXA_ESP = DataUtil.ObjectToIntTryParse(dr["ID_MEDICO_EXA_ESP"]);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.XID_MEDICO_EXA_ESP = DataUtil.ObjectToStringTryParse(dr["ID_MEDICO_EXA_ESP"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_MEDICO_EXA_ESP"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.NOMBRE_REFERENCIAL= dr["NOMBRE_REFERENCIAL"].ToString();
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString();
                        o_GEND_ITEM_EVAL_CLINICA_FICHA.RUTA_FILE = dr["RUTA_FILE"].ToString();
                        l_GEND_ITEM_EVAL_CLINICA_FICHA.Add(o_GEND_ITEM_EVAL_CLINICA_FICHA);
                    }

                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_DIENTE_PACIENTE o_GEND_DIENTE_PACIENTE = new T_GEND_DIENTE_PACIENTE();
                        o_GEND_DIENTE_PACIENTE.ID_DIENTE = DataUtil.ObjectToIntTryParse(dr["ID_DIENTE"]);
                        o_GEND_DIENTE_PACIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GEND_DIENTE_PACIENTE.ID_ESTADO_DIENTE = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_DIENTE"]); 
                        o_GEND_DIENTE_PACIENTE.XID_ESTADO_DIENTE = DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_DIENTE"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_ESTADO_DIENTE"].ToString(), VariablesWeb.AuthKey);
                        l_GEND_DIENTE_PACIENTE.Add(o_GEND_DIENTE_PACIENTE);
                    }

                    if (o_GENM_FICHA_EXAMEN.FLG_FICHA_EXAMEN)
                    {
                        foreach (DataRow dr in ds.Tables[29].Rows)
                        {
                            o_GENM_FICHA_EXAMEN.XID_FICHA_EXAMEN = CShrapEncryption.EncryptString(dr["ID_FICHA_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.ID_PERS_JUR_CENTRO_MED = DataUtil.ObjectToIntTryParse(dr["ID_PERS_JUR_CENTRO_MED"]);
                            o_GENM_FICHA_EXAMEN.XID_PERS_JUR_CENTRO_MED = CShrapEncryption.EncryptString(dr["ID_PERS_JUR_CENTRO_MED"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.ID_LOCAL_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_LOCAL_MEDICO"]);
                            o_GENM_FICHA_EXAMEN.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(dr["ID_LOCAL_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.EVAL_NRO_FICHA = DataUtil.ObjectToStringTryParse(dr["EVAL_NRO_FICHA"]);
                            o_GENM_FICHA_EXAMEN.ID_PACIENTE = DataUtil.ObjectToIntTryParse(dr["ID_PACIENTE"]);
                            o_GENM_FICHA_EXAMEN.XID_PACIENTE = CShrapEncryption.EncryptString(dr["ID_PACIENTE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                            o_GENM_FICHA_EXAMEN.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                            o_GENM_FICHA_EXAMEN.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                            o_GENM_FICHA_EXAMEN.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                            o_GENM_FICHA_EXAMEN.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.FECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);
                            o_GENM_FICHA_EXAMEN.EDAD = DataUtil.ObjectToIntTryParse(dr["EDAD"]);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_GENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_ESTADO_CIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_FISICO = CShrapEncryption.EncryptString(dr["ID_TIPO_FISICO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_COLOR_OJO = CShrapEncryption.EncryptString(dr["ID_COLOR_OJO"].ToString().Trim(), VariablesWeb.AuthKey);                            
                            o_GENM_FICHA_EXAMEN.XID_DEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_PROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_DISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.FLG_NACIDO_EXTRANJERO = DataUtil.ObjectToStringTryParse(dr["FLG_NACIDO_EXTRANJERO"].ToString().Trim());
                            o_GENM_FICHA_EXAMEN.LUGAR_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["LUGAR_NACIMIENTO"]);
                            o_GENM_FICHA_EXAMEN.HISTORIA_CLINICA = DataUtil.ObjectToStringTryParse(dr["HISTORIA_CLINICA"]);
                            o_GENM_FICHA_EXAMEN.ANIO_CLINICA = DataUtil.ObjectToStringTryParse(dr["ANIO_CLINICA"]);
                            o_GENM_FICHA_EXAMEN.FECHA_EXAMEN = DataUtil.ObjectToStringTryParse(dr["FECHA_EXAMEN"]);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.XID_TIPO_CLASE = CShrapEncryption.EncryptString(dr["ID_TIPO_CLASE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                            o_GENM_FICHA_EXAMEN.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                            o_GENM_FICHA_EXAMEN.XID_DISTRITO_DOMICILIO = CShrapEncryption.EncryptString(dr["ID_DISTRITO_DOMICILIO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.TELEFONO = DataUtil.ObjectToStringTryParse(dr["TELEFONO"]);
                            o_GENM_FICHA_EXAMEN.CELULAR = DataUtil.ObjectToStringTryParse(dr["CELULAR"]);
                            o_GENM_FICHA_EXAMEN.TELEFONO_DOMICILIO = DataUtil.ObjectToStringTryParse(dr["TELEFONO_DOMICILIO"]);
                            o_GENM_FICHA_EXAMEN.FAMILIAR_CERCANO = DataUtil.ObjectToStringTryParse(dr["FAMILIAR_CERCANO"]);
                            o_GENM_FICHA_EXAMEN.INTOLERANCIA_MEDICAMENTO = DataUtil.ObjectToStringTryParse(dr["INTOLERANCIA_MEDICAMENTO"]);
                            o_GENM_FICHA_EXAMEN.FECHA_REGLA = DataUtil.ObjectToStringTryParse(dr["FECHA_REGLA"]) == "01/01/0001" ? "" : DataUtil.ObjectToStringTryParse(dr["FECHA_REGLA"]);
                            o_GENM_FICHA_EXAMEN.FLG_SUSPENDIDO = DataUtil.ObjectToStringTryParse(dr["FLG_SUSPENDIDO"].ToString().Trim());
                            o_GENM_FICHA_EXAMEN.MOTIVO_SUSPENDIDO = DataUtil.ObjectToStringTryParse(dr["MOTIVO_SUSPENDIDO"]);
                            o_GENM_FICHA_EXAMEN.FLG_HOSPITALIZADO = DataUtil.ObjectToStringTryParse(dr["FLG_HOSPITALIZADO"].ToString().Trim());
                            o_GENM_FICHA_EXAMEN.MOTIVO_HOSPITALIZADO = DataUtil.ObjectToStringTryParse(dr["MOTIVO_HOSPITALIZADO"]);
                            o_GENM_FICHA_EXAMEN.OBS_FARMACO = DataUtil.ObjectToStringTryParse(dr["OBS_FARMACO"]);
                            o_GENM_FICHA_EXAMEN.XID_RESTRICCION_MEDICA = CShrapEncryption.EncryptString(dr["ID_RESTRICCION_MEDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.OBS_RESTRICCION = DataUtil.ObjectToStringTryParse(dr["OBS_RESTRICCION"].ToString().Trim());
                            o_GENM_FICHA_EXAMEN.FLG_APTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APTO"].ToString().Trim()));
                            o_GENM_FICHA_EXAMEN.MOTIVO_APTO = DataUtil.ObjectToStringTryParse(dr["MOTIVO_APTO"]);                          
                            o_GENM_FICHA_EXAMEN.NUMERALES_NO_APTO = DataUtil.ObjectToStringTryParse(dr["NUMERALES_NO_APTO"]);
                            o_GENM_FICHA_EXAMEN.XID_MEDICO_EVALUADOR = CShrapEncryption.EncryptString(dr["ID_MEDICO_EVALUADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.FLG_FICHA_INCOMPLETA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FICHA_INCOMPLETA"].ToString().Trim()));
                            o_GENM_FICHA_EXAMEN.FLG_REVISADO_EXAM = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVISADO_EXAM"].ToString().Trim()));
                            o_GENM_FICHA_EXAMEN.FLG_REVISADO_EVAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVISADO_EVAL"].ToString().Trim()));                           
                            o_GENM_FICHA_EXAMEN.FLG_CALIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALIFICADO"].ToString().Trim()));
                            o_GENM_FICHA_EXAMEN.FLG_CORRIGIENDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORRIGIENDO"].ToString().Trim()));
                            o_GENM_FICHA_EXAMEN.FLG_DISPENSA_MEDICA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DISPENSA_MEDICA"].ToString().Trim()));
                            o_GENM_FICHA_EXAMEN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        }

                        foreach (DataRow dr in ds.Tables[30].Rows)
                        {
                            o_GENM_EVALUACION_CLINICA.XID_EVALUACION_CLINICA = CShrapEncryption.EncryptString(dr["ID_FICHA_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_EVALUACION_CLINICA.ID_EVALUACION_CLINICA = DataUtil.ObjectToIntTryParse(dr["ID_FICHA_EXAMEN"]);
                            o_GENM_EVALUACION_CLINICA.TALLA = DataUtil.ObjectToStringTryParse(dr["TALLA"]);
                            o_GENM_EVALUACION_CLINICA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                            o_GENM_EVALUACION_CLINICA.IMC = DataUtil.ObjectToString(dr["IMC"]);
                            o_GENM_EVALUACION_CLINICA.TEMPERATURA = DataUtil.ObjectToStringTryParse(dr["TEMPERATURA"]);
                            o_GENM_EVALUACION_CLINICA.AD_500 = DataUtil.ObjectToStringTryParse(dr["AD_500"]);
                            o_GENM_EVALUACION_CLINICA.AI_500 = DataUtil.ObjectToStringTryParse(dr["AI_500"]);
                            o_GENM_EVALUACION_CLINICA.AD_1000 = DataUtil.ObjectToStringTryParse(dr["AD_1000"]);
                            o_GENM_EVALUACION_CLINICA.AI_1000 = DataUtil.ObjectToStringTryParse(dr["AI_1000"]);
                            o_GENM_EVALUACION_CLINICA.AD_2000 = DataUtil.ObjectToStringTryParse(dr["AD_2000"]);
                            o_GENM_EVALUACION_CLINICA.AI_2000 = DataUtil.ObjectToStringTryParse(dr["AI_2000"]);
                            o_GENM_EVALUACION_CLINICA.AD_3000 = DataUtil.ObjectToStringTryParse(dr["AD_3000"]);
                            o_GENM_EVALUACION_CLINICA.AI_3000 = DataUtil.ObjectToStringTryParse(dr["AI_3000"]);
                            o_GENM_EVALUACION_CLINICA.VL_OD = DataUtil.ObjectToStringTryParse(dr["VL_OD"]);
                            o_GENM_EVALUACION_CLINICA.VL_OI = DataUtil.ObjectToStringTryParse(dr["VL_OI"]);
                            o_GENM_EVALUACION_CLINICA.VL_CORR_D = DataUtil.ObjectToStringTryParse(dr["VL_CORR_D"]);
                            o_GENM_EVALUACION_CLINICA.VL_CORR_I = DataUtil.ObjectToStringTryParse(dr["VL_CORR_I"]);
                            o_GENM_EVALUACION_CLINICA.RE_D = DataUtil.ObjectToStringTryParse(dr["RE_D"]);
                            o_GENM_EVALUACION_CLINICA.RE_I = DataUtil.ObjectToStringTryParse(dr["RE_I"]);
                            o_GENM_EVALUACION_CLINICA.VC_CX_D = DataUtil.ObjectToStringTryParse(dr["VC_CX_D"]);
                            o_GENM_EVALUACION_CLINICA.VC_CX_I = DataUtil.ObjectToStringTryParse(dr["VC_CX_I"]);
                            o_GENM_EVALUACION_CLINICA.VC_CORR_D = DataUtil.ObjectToStringTryParse(dr["VC_CORR_D"]);
                            o_GENM_EVALUACION_CLINICA.VC_CORR_I = DataUtil.ObjectToStringTryParse(dr["VC_CORR_I"]);
                            o_GENM_EVALUACION_CLINICA.VP_S_CORR = DataUtil.ObjectToStringTryParse(dr["VP_S_CORR"]);
                            o_GENM_EVALUACION_CLINICA.VP_C_CORR = DataUtil.ObjectToStringTryParse(dr["VP_C_CORR"]);
                            o_GENM_EVALUACION_CLINICA.OBS_GEN_OFTALMOLOGIA = DataUtil.ObjectToStringTryParse(dr["OBS_GEN_OFTALMOLOGIA"]);
                            o_GENM_EVALUACION_CLINICA.PA_S_SIS = DataUtil.ObjectToStringTryParse(dr["PA_S_SIS"]);
                            o_GENM_EVALUACION_CLINICA.PA_S_DIA = DataUtil.ObjectToStringTryParse(dr["PA_S_DIA"]);
                            o_GENM_EVALUACION_CLINICA.PA_DC_SIS = DataUtil.ObjectToStringTryParse(dr["PA_DC_SIS"]);
                            o_GENM_EVALUACION_CLINICA.PA_DC_DIA = DataUtil.ObjectToStringTryParse(dr["PA_DC_DIA"]);
                            o_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE = CShrapEncryption.EncryptString(dr["ID_TIPO_SANGRE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_EVALUACION_CLINICA.EXAM_ESPE_ADICIONALES = DataUtil.ObjectToStringTryParse(dr["EXAM_ESPE_ADICIONALES"]);
                            o_GENM_EVALUACION_CLINICA.OBSERVACIONES_GENERALES = DataUtil.ObjectToStringTryParse(dr["OBSERVACIONES_GENERALES"]);
                            o_GENM_EVALUACION_CLINICA.FLG_FICHA_INCOMPLETA = o_GENM_FICHA_EXAMEN.FLG_FICHA_INCOMPLETA;
                            o_GENM_EVALUACION_CLINICA.FLG_REVISADO_EXAM = o_GENM_FICHA_EXAMEN.FLG_REVISADO_EXAM;
                            o_GENM_EVALUACION_CLINICA.FLG_REVISADO_EVAL = o_GENM_FICHA_EXAMEN.FLG_REVISADO_EVAL;
                            o_GENM_EVALUACION_CLINICA.FLG_CALIFICADO = o_GENM_FICHA_EXAMEN.FLG_CALIFICADO;
                            o_GENM_EVALUACION_CLINICA.FLG_CORRIGIENDO = o_GENM_FICHA_EXAMEN.FLG_CORRIGIENDO;
                        }
                    }
                    else
                    {
                        o_GENM_FICHA_EXAMEN.FLG_NACIDO_EXTRANJERO = "0";
                        o_GENM_FICHA_EXAMEN.FLG_SUSPENDIDO = "0";
                        o_GENM_FICHA_EXAMEN.FLG_HOSPITALIZADO = "0";
                    }

                    cn.Close();
                   
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_DOCUMENTO = l_MAE_TIPO_DOCUMENTO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_NACIONALIDAD = l_MAE_NACIONALIDAD;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_ESTADO_CIVIL = l_MAE_TIPO_ESTADO_CIVIL;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_GENERO = l_MAE_TIPO_GENERO;
                    o_GENM_FICHA_EXAMEN.l_T_GENM_DEPARTAMENTO = l_GENM_DEPARTAMENTO;
                    o_GENM_FICHA_EXAMEN.l_T_GENM_DISTRITO = l_GENM_DISTRITO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_FISICO = l_MAE_TIPO_FISICO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_COLOR_CABELLO = l_MAE_COLOR_CABELLO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_COLOR_OJO = l_MAE_COLOR_OJO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_MOTIVO_EVA_LIC = l_MAE_TIPO_MOTIVO_EVA_LIC;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_CLASE = l_MAE_TIPO_CLASE;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_LICENCIA = l_MAE_TIPO_LICENCIA;
                    o_GENM_FICHA_EXAMEN.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_ESTADO_PACIENTE = l_MAE_ESTADO_PACIENTE;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_ADVERBIO = l_MAE_ADVERBIO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_ENFERMEDAD = l_MAE_ENFERMEDAD;
                    o_GENM_FICHA_EXAMEN.l_T_GENM_PROVINCIA = l_GENM_PROVINCIA;
                    o_GENM_FICHA_EXAMEN.l_T_GENM_DISTRITO_DOMICILIO = l_GENM_DISTRITO_DOMICILIO;
                    o_GENM_FICHA_EXAMEN.l_T_MAE_RESTRICCION_MEDICA = l_MAE_RESTRICCION_MEDICA;
                    o_GENM_FICHA_EXAMEN.l_T_GEND_FAMILIA_CLINICA = l_GEND_FAMILIA_CLINICA;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_TIPO_RESULTADO_EXAMEN_OPC1 = l_MAE_TIPO_RESULTADO_EXAMEN_OPC1;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_TIPO_RESULTADO_EXAMEN_OPC2 = l_MAE_TIPO_RESULTADO_EXAMEN_OPC2;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_TIPO_CONTROL_MEDICO = l_MAE_TIPO_CONTROL_MEDICO;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_MEDICO_EVALUADOR = l_MAE_MEDICO_EVALUADOR;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_MEDICO_EXA_ESP = l_MAE_MEDICO_EXA_ESP;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_ESTADO_DIENTE = l_MAE_ESTADO_DIENTE;
                    o_GENM_EVALUACION_CLINICA.l_T_MAE_TIPO_SANGRE = l_MAE_TIPO_SANGRE;
                    o_GENM_EVALUACION_CLINICA.l_T_GEND_ITEM_EVAL_CLINICA_FICHA = l_GEND_ITEM_EVAL_CLINICA_FICHA;
                    o_GENM_EVALUACION_CLINICA.l_T_GEND_DIENTE_PACIENTE = l_GEND_DIENTE_PACIENTE;
                    o_GENM_FICHA_EXAMEN.o_T_GENM_EVALUACION_CLINICA = o_GENM_EVALUACION_CLINICA;
                    
                    return o_GENM_FICHA_EXAMEN;
                }
            }
        }
        public Dictionary<string, object> Prd_Insertar_Ficha_Examen(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_INSERTAR_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pers_Jur_Centro_Med", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_PERS_JUR_CENTRO_MED, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_LOCAL_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Paciente", OracleDbType.Int32, ParameterDirection.Input).Value = (oFicha.XID_PACIENTE == null || DataUtil.NullString(oFicha.XID_PACIENTE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_PACIENTE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NOMBRE).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.APELLIDO_PATERNO).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.APELLIDO_MATERNO).ToUpper();
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_NACIONALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oFicha.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Edad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oFicha.EDAD);                    
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_GENERO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_ESTADO_CIVIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_FISICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Color_Cabello", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_COLOR_CABELLO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Color_Ojo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_COLOR_OJO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_DEPARTAMENTO == null || DataUtil.NullString(oFicha.XID_DEPARTAMENTO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_DEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_PROVINCIA == null || DataUtil.NullString(oFicha.XID_PROVINCIA).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_PROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Int32, ParameterDirection.Input).Value = (oFicha.XID_DISTRITO == null || DataUtil.NullString(oFicha.XID_DISTRITO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Lugar_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.LUGAR_NACIMIENTO).ToUpper();
                    cmd.Parameters.Add("In_Flg_Nacido_Extranjero", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FLG_NACIDO_EXTRANJERO.Trim());
                    cmd.Parameters.Add("In_Historia_Clinica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.HISTORIA_CLINICA).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Examen", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oFicha.FECHA_EXAMEN).Date;
                    cmd.Parameters.Add("In_Id_Tipo_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_MOTIVO_EVA_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Clase", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_CLASE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oFicha.FECHA_VENCIMIENTO).Date;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.DIRECCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Distrito_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_DISTRITO_DOMICILIO == null || oFicha.XID_DISTRITO_DOMICILIO.Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(oFicha.XID_DISTRITO_DOMICILIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.TELEFONO);
                    cmd.Parameters.Add("In_Celular", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.CELULAR);
                    cmd.Parameters.Add("In_Telefono_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.TELEFONO_DOMICILIO);
                    cmd.Parameters.Add("In_Familiar_Cercano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FAMILIAR_CERCANO).ToUpper();
                    cmd.Parameters.Add("In_Intolerancia_Medicamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.INTOLERANCIA_MEDICAMENTO);
                    cmd.Parameters.Add("In_Fecha_Regla", OracleDbType.Date, ParameterDirection.Input).Value = (oFicha.FECHA_REGLA == null || DataUtil.NullString(oFicha.FECHA_REGLA).Trim().Equals(string.Empty)) ? (DateTime?) null : Convert.ToDateTime(oFicha.FECHA_REGLA).Date;
                    cmd.Parameters.Add("In_Flg_Suspendido", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FLG_SUSPENDIDO.Trim());
                    cmd.Parameters.Add("In_Motivo_Suspendido", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_SUSPENDIDO);
                    cmd.Parameters.Add("In_Flg_Hospitalizado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FLG_HOSPITALIZADO.Trim());
                    cmd.Parameters.Add("In_Motivo_Hospitalizado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_HOSPITALIZADO);
                    cmd.Parameters.Add("In_Obs_Farmaco", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.OBS_FARMACO);
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_RESTRICCION_MEDICA == null || DataUtil.NullString(oFicha.XID_RESTRICCION_MEDICA).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(oFicha.XID_RESTRICCION_MEDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Obs_Restriccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.OBS_RESTRICCION);
                    cmd.Parameters.Add("In_Flg_Apto", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_APTO);
                    cmd.Parameters.Add("In_Motivo_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_APTO);
                    cmd.Parameters.Add("In_Numerales_No_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NUMERALES_NO_APTO);
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_MEDICO_EVALUADOR == null || DataUtil.NullString(oFicha.XID_MEDICO_EVALUADOR).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_MEDICO_EVALUADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Ficha_Incompleta", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_FICHA_INCOMPLETA);
                    cmd.Parameters.Add("In_Flg_Revisado_Exam", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EXAM);
                    cmd.Parameters.Add("In_Flg_Revisado_Eval", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EVAL);
                    cmd.Parameters.Add("In_Flg_Calificado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CALIFICADO);
                    cmd.Parameters.Add("In_Flg_Corrigiendo", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CORRIGIENDO);
                    cmd.Parameters.Add("In_Flg_Dispensa_medica", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_DISPENSA_MEDICA);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oFicha.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oFicha.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Familia", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleFamiliar.ToString();
                    cmd.Parameters.Add("In_Xml_Enfermedad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEnfermedad.ToString();
                    cmd.Parameters.Add("In_Talla", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.TALLA);
                    cmd.Parameters.Add("In_Peso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PESO);
                    cmd.Parameters.Add("In_Imc", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.IMC);
                    cmd.Parameters.Add("In_Temperatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.TEMPERATURA);
                    cmd.Parameters.Add("In_Ad_500", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_500);
                    cmd.Parameters.Add("In_Ai_500", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_500);
                    cmd.Parameters.Add("In_Ad_1000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_1000);
                    cmd.Parameters.Add("In_Ai_1000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_1000);
                    cmd.Parameters.Add("In_Ad_2000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_2000);
                    cmd.Parameters.Add("In_Ai_2000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_2000);
                    cmd.Parameters.Add("In_Ad_3000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_3000);
                    cmd.Parameters.Add("In_Ai_3000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_3000);
                    cmd.Parameters.Add("In_Vl_Od", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_OD);
                    cmd.Parameters.Add("In_Vl_Oi", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_OI);
                    cmd.Parameters.Add("In_Vl_Corr_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_CORR_D);
                    cmd.Parameters.Add("In_Vl_Corr_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_CORR_I);
                    cmd.Parameters.Add("In_Re_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.RE_D);
                    cmd.Parameters.Add("In_Re_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.RE_I);
                    cmd.Parameters.Add("In_Vc_Cx_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CX_D);
                    cmd.Parameters.Add("In_Vc_Cx_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CX_I);
                    cmd.Parameters.Add("In_Vc_Corr_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CORR_D);
                    cmd.Parameters.Add("In_Vc_Corr_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CORR_I);
                    cmd.Parameters.Add("In_Vp_S_Corr", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VP_S_CORR);
                    cmd.Parameters.Add("In_Vp_C_Corr", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VP_C_CORR);
                    cmd.Parameters.Add("In_Obs_Gen_Oftalmologia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.OBS_GEN_OFTALMOLOGIA);
                    cmd.Parameters.Add("In_Pa_S_Sis", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_S_SIS);
                    cmd.Parameters.Add("In_Pa_S_Dia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_S_DIA);
                    cmd.Parameters.Add("In_Pa_Dc_Sis", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_DC_SIS);
                    cmd.Parameters.Add("In_Pa_Dc_Dia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_DC_DIA);
                    cmd.Parameters.Add("In_Id_Tipo_Sangre", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.o_T_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE == null || DataUtil.NullString(oFicha.o_T_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.o_T_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Exam_Espe_Adicionales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.EXAM_ESPE_ADICIONALES);
                    cmd.Parameters.Add("In_Obs_Generales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.OBSERVACIONES_GENERALES);
                    cmd.Parameters.Add("In_Xml_ItemEval", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemEval.ToString();
                    cmd.Parameters.Add("In_Xml_DientePaciente", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDientePaciente.ToString();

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

        public Dictionary<string, object> Prd_Actualiza_Ficha_Examen(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_ACTUALIZA_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_FICHA_EXAMEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_LOCAL_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Exam_Espe_Adicionales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.EXAM_ESPE_ADICIONALES);
                    cmd.Parameters.Add("In_Obs_Generales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.OBSERVACIONES_GENERALES);
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_RESTRICCION_MEDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Obs_Restriccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.OBS_RESTRICCION);
                    cmd.Parameters.Add("In_Flg_Apto", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_APTO);
                    cmd.Parameters.Add("In_Motivo_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_APTO);
                    cmd.Parameters.Add("In_Numerales_No_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NUMERALES_NO_APTO);
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_MEDICO_EVALUADOR == null || DataUtil.NullString(oFicha.XID_MEDICO_EVALUADOR).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_MEDICO_EVALUADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Revisado_Exam", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EXAM);
                    cmd.Parameters.Add("In_Flg_Revisado_Eval", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EVAL);
                    cmd.Parameters.Add("In_Flg_Calificado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CALIFICADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oFicha.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oFicha.FEC_ACT;
                    cmd.Parameters.Add("In_Xml_Familia", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleFamiliar.ToString();
                    cmd.Parameters.Add("In_Xml_Enfermedad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEnfermedad.ToString();
                    cmd.Parameters.Add("In_Xml_ItemEval", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemEval.ToString();
                    cmd.Parameters.Add("In_Xml_DientePaciente", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDientePaciente.ToString();
                    cmd.Parameters.Add("In_Xcode", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.XCODE).ToUpper();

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

        public Dictionary<string, object> Prd_Corregir_Ficha_Examen_Exam(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_CORREGIR_FICHA_EXAMEN_EXAM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_FICHA_EXAMEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pers_Jur_Centro_Med", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_PERS_JUR_CENTRO_MED, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_LOCAL_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Paciente", OracleDbType.Int32, ParameterDirection.Input).Value = oFicha.XID_PACIENTE == null ? "0" : CShrapEncryption.DecryptString(oFicha.XID_PACIENTE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NOMBRE).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.APELLIDO_PATERNO).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.APELLIDO_MATERNO).ToUpper();                    
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_NACIONALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oFicha.FECHA_NACIMIENTO).Date;
                    cmd.Parameters.Add("In_Edad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(oFicha.EDAD);
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_GENERO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_ESTADO_CIVIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Fisico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_FISICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Color_Cabello", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_COLOR_CABELLO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Color_Ojo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_COLOR_OJO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_DEPARTAMENTO == null || DataUtil.NullString(oFicha.XID_DEPARTAMENTO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_DEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_PROVINCIA == null || DataUtil.NullString(oFicha.XID_PROVINCIA).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_PROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_DISTRITO == null || DataUtil.NullString(oFicha.XID_DISTRITO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Lugar_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.LUGAR_NACIMIENTO).ToUpper();
                    cmd.Parameters.Add("In_Flg_Nacido_Extranjero", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FLG_NACIDO_EXTRANJERO.Trim());
                    cmd.Parameters.Add("In_Historia_Clinica", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.HISTORIA_CLINICA).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Examen", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oFicha.FECHA_EXAMEN).Date;
                    cmd.Parameters.Add("In_Id_Tipo_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_MOTIVO_EVA_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Id_Tipo_Clase", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_TIPO_CLASE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(oFicha.FECHA_VENCIMIENTO).Date;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.DIRECCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Distrito_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_DISTRITO_DOMICILIO == null || oFicha.XID_DISTRITO_DOMICILIO.Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(oFicha.XID_DISTRITO_DOMICILIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.TELEFONO);
                    cmd.Parameters.Add("In_Celular", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.CELULAR);
                    cmd.Parameters.Add("In_Telefono_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.TELEFONO_DOMICILIO);
                    cmd.Parameters.Add("In_Familiar_Cercano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FAMILIAR_CERCANO).ToUpper();
                    cmd.Parameters.Add("In_Intolerancia_Medicamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.INTOLERANCIA_MEDICAMENTO);
                    cmd.Parameters.Add("In_Fecha_Regla", OracleDbType.Date, ParameterDirection.Input).Value = (oFicha.FECHA_REGLA == null || DataUtil.NullString(oFicha.FECHA_REGLA).Trim().Equals(string.Empty)) ? (DateTime?)null : Convert.ToDateTime(oFicha.FECHA_REGLA).Date;
                    cmd.Parameters.Add("In_Flg_Suspendido", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FLG_SUSPENDIDO.Trim());
                    cmd.Parameters.Add("In_Motivo_Suspendido", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_SUSPENDIDO);
                    cmd.Parameters.Add("In_Flg_Hospitalizado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.FLG_HOSPITALIZADO.Trim());
                    cmd.Parameters.Add("In_Motivo_Hospitalizado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_HOSPITALIZADO);
                    cmd.Parameters.Add("In_Obs_Farmaco", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.OBS_FARMACO);
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_RESTRICCION_MEDICA == null || DataUtil.NullString(oFicha.XID_RESTRICCION_MEDICA).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(oFicha.XID_RESTRICCION_MEDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Obs_Restriccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.OBS_RESTRICCION);
                    cmd.Parameters.Add("In_Flg_Apto", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_APTO);
                    cmd.Parameters.Add("In_Motivo_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_APTO);
                    cmd.Parameters.Add("In_Numerales_No_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NUMERALES_NO_APTO);
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_MEDICO_EVALUADOR == null || DataUtil.NullString(oFicha.XID_MEDICO_EVALUADOR).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_MEDICO_EVALUADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Ficha_Incompleta", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_FICHA_INCOMPLETA);
                    cmd.Parameters.Add("In_Flg_Revisado_Exam", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EXAM);
                    cmd.Parameters.Add("In_Flg_Revisado_Eval", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EVAL);
                    cmd.Parameters.Add("In_Flg_Calificado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CALIFICADO);
                    cmd.Parameters.Add("In_Flg_Corrigiendo", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CORRIGIENDO);
                    cmd.Parameters.Add("In_Flg_Dispensa_medica", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_DISPENSA_MEDICA);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oFicha.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oFicha.FEC_ACT;
                    cmd.Parameters.Add("In_Xml_Familia", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleFamiliar.ToString();
                    cmd.Parameters.Add("In_Xml_Enfermedad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEnfermedad.ToString();
                    cmd.Parameters.Add("In_Talla", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.TALLA);
                    cmd.Parameters.Add("In_Peso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PESO);
                    cmd.Parameters.Add("In_Imc", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.IMC);
                    cmd.Parameters.Add("In_Temperatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.TEMPERATURA);
                    cmd.Parameters.Add("In_Ad_500", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_500);
                    cmd.Parameters.Add("In_Ai_500", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_500);
                    cmd.Parameters.Add("In_Ad_1000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_1000);
                    cmd.Parameters.Add("In_Ai_1000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_1000);
                    cmd.Parameters.Add("In_Ad_2000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_2000);
                    cmd.Parameters.Add("In_Ai_2000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_2000);
                    cmd.Parameters.Add("In_Ad_3000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AD_3000);
                    cmd.Parameters.Add("In_Ai_3000", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.AI_3000);
                    cmd.Parameters.Add("In_Vl_Od", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_OD);
                    cmd.Parameters.Add("In_Vl_Oi", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_OI);
                    cmd.Parameters.Add("In_Vl_Corr_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_CORR_D);
                    cmd.Parameters.Add("In_Vl_Corr_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VL_CORR_I);
                    cmd.Parameters.Add("In_Re_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.RE_D);
                    cmd.Parameters.Add("In_Re_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.RE_I);
                    cmd.Parameters.Add("In_Vc_Cx_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CX_D);
                    cmd.Parameters.Add("In_Vc_Cx_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CX_I);
                    cmd.Parameters.Add("In_Vc_Corr_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CORR_D);
                    cmd.Parameters.Add("In_Vc_Corr_I", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VC_CORR_I);
                    cmd.Parameters.Add("In_Vp_S_Corr", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VP_S_CORR);
                    cmd.Parameters.Add("In_Vp_C_Corr", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.VP_C_CORR);
                    cmd.Parameters.Add("In_Obs_Gen_Oftalmologia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.OBS_GEN_OFTALMOLOGIA);
                    cmd.Parameters.Add("In_Pa_S_Sis", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_S_SIS);
                    cmd.Parameters.Add("In_Pa_S_Dia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_S_DIA);
                    cmd.Parameters.Add("In_Pa_Dc_Sis", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_DC_SIS);
                    cmd.Parameters.Add("In_Pa_Dc_Dia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.PA_DC_DIA);
                    cmd.Parameters.Add("In_Id_Tipo_Sangre", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.o_T_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE == null || DataUtil.NullString(oFicha.o_T_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.o_T_GENM_EVALUACION_CLINICA.XID_TIPO_SANGRE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Exam_Espe_Adicionales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.EXAM_ESPE_ADICIONALES);
                    cmd.Parameters.Add("In_Obs_Generales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.OBSERVACIONES_GENERALES);
                    cmd.Parameters.Add("In_Xml_ItemEval", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemEval.ToString();
                    cmd.Parameters.Add("In_Xml_DientePaciente", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDientePaciente.ToString();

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

        public Dictionary<string, object> Prd_Corregir_Ficha_Examen_Eval(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_CORREGIR_FICHA_EXAMEN_EVAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_FICHA_EXAMEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_LOCAL_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Exam_Espe_Adicionales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.EXAM_ESPE_ADICIONALES);
                    cmd.Parameters.Add("In_Obs_Generales", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.o_T_GENM_EVALUACION_CLINICA.OBSERVACIONES_GENERALES);
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oFicha.XID_RESTRICCION_MEDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Obs_Restriccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.OBS_RESTRICCION);
                    cmd.Parameters.Add("In_Flg_Apto", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_APTO);
                    cmd.Parameters.Add("In_Motivo_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.MOTIVO_APTO);
                    cmd.Parameters.Add("In_Numerales_No_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.NUMERALES_NO_APTO);
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oFicha.XID_MEDICO_EVALUADOR == null || DataUtil.NullString(oFicha.XID_MEDICO_EVALUADOR).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(oFicha.XID_MEDICO_EVALUADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Revisado_Exam", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EXAM);
                    cmd.Parameters.Add("In_Flg_Revisado_Eval", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_REVISADO_EVAL);
                    cmd.Parameters.Add("In_Flg_Calificado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CALIFICADO);
                    cmd.Parameters.Add("In_Flg_Corrigiendo", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oFicha.FLG_CORRIGIENDO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oFicha.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oFicha.FEC_ACT;
                    cmd.Parameters.Add("In_Xml_Familia", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleFamiliar.ToString();
                    cmd.Parameters.Add("In_Xml_Enfermedad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEnfermedad.ToString();
                    cmd.Parameters.Add("In_Xml_ItemEval", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemEval.ToString();
                    cmd.Parameters.Add("In_Xml_DientePaciente", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleDientePaciente.ToString();
                    cmd.Parameters.Add("In_Xcode", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oFicha.XCODE).ToUpper();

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

        public T_GENM_PERSONA_NATURAL Prd_Lista_Persona_Dni(int Id_TipoDocumento, string NumeroDocumento, int Id_LocalMedico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_LISTA_PERSONA_DNI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_TipoDocumento);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NumeroDocumento.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_LocalMedico);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parentesco", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Enfermedad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;          

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_NATURAL obj_Genm_Persona_Natural = null;
                    T_GENM_FICHA_EXAMEN o_GENM_FICHA_EXAMEN = new T_GENM_FICHA_EXAMEN();
                    List<T_GEND_FAMILIA_CLINICA> l_GEND_FAMILIA_CLINICA = new List<T_GEND_FAMILIA_CLINICA>();
                    List <T_MAE_ENFERMEDAD> l_MAE_ENFERMEDAD = new List<T_MAE_ENFERMEDAD>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        obj_Genm_Persona_Natural.XID_PACIENTE = CShrapEncryption.EncryptString(dr["ID_PACIENTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        obj_Genm_Persona_Natural.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        obj_Genm_Persona_Natural.XID_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["ID_NACIONALIDAD"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);
                        obj_Genm_Persona_Natural.XTIPOGENERO = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_GENERO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XTIPOESTADOCIVIL = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ESTADO_CIVIL"]).Equals(string.Empty) || DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ESTADO_CIVIL"]).Equals("O") ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_DESCRIPCION_FISICA = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_FISICO"]).Equals(string.Empty) || DataUtil.ObjectToStringTryParse(dr["ID_TIPO_FISICO"]).Equals("O") ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_FISICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_COLOR_CABELLO = DataUtil.ObjectToStringTryParse(dr["ID_COLOR_CABELLO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_COLOR_OJOS = DataUtil.ObjectToStringTryParse(dr["ID_COLOR_OJOS"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_COLOR_OJOS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDEPARTAMENTO = DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]).Equals(string.Empty) || DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]).Equals("0") ? "" : CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA = DataUtil.ObjectToStringTryParse(dr["ID_PROVINCIA"]).Equals(string.Empty) || DataUtil.ObjectToStringTryParse(dr["ID_PROVINCIA"]).Equals("0") ? "" : CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO = DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]).Equals(string.Empty) || DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]).Equals("0") ? "" : CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.LUGAR_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["LUGAR_NACIMIENTO"]);
                        obj_Genm_Persona_Natural.FLG_NACIDO_EXTRANJERO = DataUtil.ObjectToStringTryParse(dr["FLG_NACIDO_EXTRANJERO"]);
                        obj_Genm_Persona_Natural.XID_TIPO_SANGRE = DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SANGRE"]).Equals(string.Empty) || DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SANGRE"]).Equals("0") ? "" : CShrapEncryption.EncryptString(dr["ID_TIPO_SANGRE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FLG_APTO = DataUtil.ObjectStringToBoolean(dr["FLG_APTO"]); 
                        obj_Genm_Persona_Natural.MOTIVO_APTO = DataUtil.ObjectToStringTryParse(dr["MOTIVO_APTO"]);
                        obj_Genm_Persona_Natural.FLG_DISPENSA_MEDICA = DataUtil.ObjectStringToBoolean(dr["FLG_DISPENSA_MEDICA"]);
                        obj_Genm_Persona_Natural.FLG_MISMO_LOCAL_MEDICO = DataUtil.ObjectStringToBoolean(dr["FLG_MISMO_LOCAL_MEDICO"]);
                        obj_Genm_Persona_Natural.FLG_TIENE_FICHA_MEDICA = DataUtil.ObjectStringToBoolean(dr["FLG_FICHA_EXAMEN"]);

                        if (obj_Genm_Persona_Natural.FLG_TIENE_FICHA_MEDICA && obj_Genm_Persona_Natural.FLG_MISMO_LOCAL_MEDICO)
                        {
                            o_GENM_FICHA_EXAMEN.HISTORIA_CLINICA = DataUtil.ObjectToString(dr["HISTORIA_CLINICA"]);
                            o_GENM_FICHA_EXAMEN.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                            o_GENM_FICHA_EXAMEN.XID_DISTRITO_DOMICILIO = CShrapEncryption.EncryptString(dr["ID_DISTRITO_DOMICILIO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_GENM_FICHA_EXAMEN.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                            o_GENM_FICHA_EXAMEN.CELULAR = DataUtil.ObjectToString(dr["CELULAR"]);
                            o_GENM_FICHA_EXAMEN.TELEFONO_DOMICILIO = DataUtil.ObjectToString(dr["TELEFONO_DOMICILIO"]);
                            o_GENM_FICHA_EXAMEN.FAMILIAR_CERCANO = DataUtil.ObjectToString(dr["FAMILIAR_CERCANO"]);
                            o_GENM_FICHA_EXAMEN.INTOLERANCIA_MEDICAMENTO = DataUtil.ObjectToString(dr["INTOLERANCIA_MEDICAMENTO"]);
                            o_GENM_FICHA_EXAMEN.FLG_SUSPENDIDO = DataUtil.ObjectToStringTryParse(dr["FLG_SUSPENDIDO"]);
                            o_GENM_FICHA_EXAMEN.MOTIVO_SUSPENDIDO = DataUtil.ObjectToString(dr["MOTIVO_SUSPENDIDO"]);
                            o_GENM_FICHA_EXAMEN.FLG_HOSPITALIZADO = DataUtil.ObjectToStringTryParse(dr["FLG_HOSPITALIZADO"]);
                            o_GENM_FICHA_EXAMEN.MOTIVO_HOSPITALIZADO = DataUtil.ObjectToString(dr["MOTIVO_HOSPITALIZADO"]);
                            o_GENM_FICHA_EXAMEN.OBS_FARMACO = DataUtil.ObjectToString(dr["OBS_FARMACO"]);

                            foreach (DataRow drow in ds.Tables[1].Rows)
                            {
                                T_GEND_FAMILIA_CLINICA o_GEND_FAMILIA_CLINICA = new T_GEND_FAMILIA_CLINICA();
                                o_GEND_FAMILIA_CLINICA.ID_PARENTESCO = DataUtil.ObjectToIntTryParse(drow["ID_PARENTESCO"]);
                                o_GEND_FAMILIA_CLINICA.DESCRIPCION = drow["DESCRIPCION"].ToString();
                                o_GEND_FAMILIA_CLINICA.ID_ESTADO_PACIENTE = DataUtil.ObjectToIntTryParse(drow["ID_ESTADO_PACIENTE"]);
                                o_GEND_FAMILIA_CLINICA.XID_ESTADO_PACIENTE = DataUtil.ObjectToStringTryParse(drow["ID_ESTADO_PACIENTE"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(drow["ID_ESTADO_PACIENTE"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.XASMA_ALERGIA = DataUtil.ObjectToStringTryParse(drow["ASMA_ALERGIA"]).Equals(string.Empty) ? CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey) : CShrapEncryption.EncryptString(drow["ASMA_ALERGIA"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.XCANCER = DataUtil.ObjectToStringTryParse(drow["CANCER"]).Equals(string.Empty) ? CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey) : CShrapEncryption.EncryptString(drow["CANCER"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.XDIABETES = DataUtil.ObjectToStringTryParse(drow["DIABETES"]).Equals(string.Empty) ? CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey) : CShrapEncryption.EncryptString(drow["DIABETES"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.XCARDIACA = DataUtil.ObjectToStringTryParse(drow["CARDIACA"]).Equals(string.Empty) ? CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey) : CShrapEncryption.EncryptString(drow["CARDIACA"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.XDIGESTIVA = DataUtil.ObjectToStringTryParse(drow["DIGESTIVA"]).Equals(string.Empty) ? CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey) : CShrapEncryption.EncryptString(drow["DIGESTIVA"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.XRENAL = DataUtil.ObjectToStringTryParse(drow["RENAL"]).Equals(string.Empty) ? CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey) : CShrapEncryption.EncryptString(drow["RENAL"].ToString(), VariablesWeb.AuthKey);
                                o_GEND_FAMILIA_CLINICA.ASMA_ALERGIA = DataUtil.ObjectToIntTryParse(drow["ASMA_ALERGIA"]);
                                o_GEND_FAMILIA_CLINICA.CANCER = DataUtil.ObjectToIntTryParse(drow["CANCER"]);
                                o_GEND_FAMILIA_CLINICA.DIABETES = DataUtil.ObjectToIntTryParse(drow["DIABETES"]);
                                o_GEND_FAMILIA_CLINICA.CARDIACA = DataUtil.ObjectToIntTryParse(drow["CARDIACA"]);
                                o_GEND_FAMILIA_CLINICA.DIGESTIVA = DataUtil.ObjectToIntTryParse(drow["DIGESTIVA"]);
                                o_GEND_FAMILIA_CLINICA.RENAL = DataUtil.ObjectToIntTryParse(drow["RENAL"]);
                                l_GEND_FAMILIA_CLINICA.Add(o_GEND_FAMILIA_CLINICA);
                            }
                            
                            foreach (DataRow drow in ds.Tables[2].Rows)
                            {
                                T_MAE_ENFERMEDAD o_MAE_ENFERMEDAD = new T_MAE_ENFERMEDAD();
                                o_MAE_ENFERMEDAD.XID_ENFERMEDAD = CShrapEncryption.EncryptString(drow["ID_ENFERMEDAD"].ToString(), VariablesWeb.AuthKey);
                                o_MAE_ENFERMEDAD.ID_ENFERMEDAD = DataUtil.ObjectToIntTryParse(drow["ID_ENFERMEDAD"]);
                                o_MAE_ENFERMEDAD.ID_ADVERBIO = DataUtil.ObjectToIntTryParse(drow["ID_ADVERBIO"]);
                                o_MAE_ENFERMEDAD.DESCRIPCION = drow["DESCRIPCION"].ToString();
                                o_MAE_ENFERMEDAD.XID_ENFERMEDAD_FICHA = DataUtil.ObjectToStringTryParse(drow["ID_ENFERMEDAD_FICHA"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(drow["ID_ENFERMEDAD_FICHA"].ToString(), VariablesWeb.AuthKey);
                                o_MAE_ENFERMEDAD.XID_ADVERBIO = DataUtil.ObjectToStringTryParse(drow["ID_ADVERBIO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(drow["ID_ADVERBIO"].ToString(), VariablesWeb.AuthKey);
                                l_MAE_ENFERMEDAD.Add(o_MAE_ENFERMEDAD);
                            }

                            o_GENM_FICHA_EXAMEN.l_T_GEND_FAMILIA_CLINICA = l_GEND_FAMILIA_CLINICA;
                            o_GENM_FICHA_EXAMEN.l_T_MAE_ENFERMEDAD = l_MAE_ENFERMEDAD;
                            obj_Genm_Persona_Natural.O_GENM_FICHA_EXAMEN = o_GENM_FICHA_EXAMEN;
                        }                       
                    }

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public List<T_GEND_DIENTE_PACIENTE> Prd_Lista_Diente_Paciente(int Id_TipoDocumento, string NumeroDocumento, int Id_PersonaJuridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_LISTA_DIENTE_PACIENTE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_TipoDocumento);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NumeroDocumento.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_PersonaJuridica);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    List<T_GEND_DIENTE_PACIENTE> l_GEND_DIENTE_PACIENTE = new List<T_GEND_DIENTE_PACIENTE>();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DIENTE_PACIENTE o_GEND_DIENTE_PACIENTE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_DIENTE_PACIENTE = new T_GEND_DIENTE_PACIENTE();
                        o_GEND_DIENTE_PACIENTE.ID_DIENTE = DataUtil.ObjectToIntTryParse(dr["ID_DIENTE"]);
                        o_GEND_DIENTE_PACIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GEND_DIENTE_PACIENTE.ID_ESTADO_DIENTE = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_DIENTE"]); 
                        o_GEND_DIENTE_PACIENTE.XID_ESTADO_DIENTE = DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_DIENTE"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_ESTADO_DIENTE"].ToString(), VariablesWeb.AuthKey);
                        l_GEND_DIENTE_PACIENTE.Add(o_GEND_DIENTE_PACIENTE);
                    }

                    cn.Close();
                    return l_GEND_DIENTE_PACIENTE;
                }
            }
        }

        public List<T_GENM_FICHA_EXAMEN> Prd_Pag_Ficha_Examen(int In_Id_Pers_Jur_Centro_Med, int In_Id_Centro_Medico, string In_Nombre, string In_Apellido_Paterno, string In_Apellido_Materno, int In_Id_Tipo_Documento, string In_Numero_Documento, string In_Fecha_Inicio , string In_Fecha_Fin , int In_Id_Tipo_Motivo_Eva_Lic, string In_Flg_Apto, bool In_Flg_Perfil_Medico_Evaluador, bool In_Flg_Perfil_Medico_Auditor, bool In_Flg_Perfil_Medico_Dgac, bool In_Flg_Registros_De_Hoy, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_PAG_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pers_Jur_Centro_Med", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Pers_Jur_Centro_Med);
                    cmd.Parameters.Add("In_Id_Tipo_Centro_Medico", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Centro_Medico);
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Nombre).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Apellido_Paterno).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Apellido_Materno).ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Tipo_Documento);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Numero_Documento).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(In_Fecha_Inicio == "" ? null : In_Fecha_Inicio);
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(In_Fecha_Fin == "" ? null : In_Fecha_Fin);
                    cmd.Parameters.Add("In_Id_Tipo_Motivo_Eva_Lic", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Tipo_Motivo_Eva_Lic);
                    cmd.Parameters.Add("In_Flg_Apto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Flg_Apto).ToUpper();
                    cmd.Parameters.Add("In_Flg_Registros_De_Hoy", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(In_Flg_Registros_De_Hoy);
                    cmd.Parameters.Add("In_Flg_Medico_Auditor", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(In_Flg_Perfil_Medico_Auditor);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FICHA_EXAMEN> l_Ficha = new List<T_GENM_FICHA_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FICHA_EXAMEN o_Ficha = new T_GENM_FICHA_EXAMEN();
                        o_Ficha.XID_FICHA_EXAMEN = CShrapEncryption.EncryptString(dr["ID_FICHA_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Ficha.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Ficha.DESC_FECHA_EXAMEN = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_EXAMEN"]);
                        o_Ficha.CENTRO_MEDICO = DataUtil.ObjectToStringTryParse(dr["CENTRO_MEDICO"]);
                        o_Ficha.HISTORIA_CLINICA = DataUtil.ObjectToStringTryParse(dr["HISTORIA_CLINICA"]);
                        o_Ficha.EVAL_NRO_FICHA = DataUtil.ObjectToStringTryParse(dr["EVAL_NRO_FICHA"]);
                        o_Ficha.XID_PERS_JUR_CENTRO_MED = CShrapEncryption.EncryptString(dr["ID_PERS_JUR_CENTRO_MED"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Ficha.RESULTADO = DataUtil.ObjectToStringTryParse(dr["FLG_APTO"]).Equals(string.Empty) ? "N/A" : DataUtil.ObjectStringToBoolean(dr["FLG_APTO"]) == true ? "APTO" : "NO APTO";
                        o_Ficha.FLG_FICHA_INCOMPLETA = DataUtil.ObjectStringToBoolean(dr["FLG_FICHA_INCOMPLETA"]);
                        o_Ficha.FLG_REVISADO_EXAM = DataUtil.ObjectStringToBoolean(dr["FLG_REVISADO_EXAM"]);
                        o_Ficha.FLG_REVISADO_EVAL = DataUtil.ObjectStringToBoolean(dr["FLG_REVISADO_EVAL"]);
                        o_Ficha.FLG_CALIFICADO = DataUtil.ObjectStringToBoolean(dr["FLG_CALIFICADO"]);
                        o_Ficha.FLG_EVALUACION_MAS_RECIENTE = DataUtil.ObjectStringToBoolean(dr["FLG_EVALUACION_MAS_RECIENTE"]);
                        o_Ficha.RESULTADO = (o_Ficha.FLG_FICHA_INCOMPLETA) ? "FICHA INCOMPLETA" : (!o_Ficha.FLG_CALIFICADO) ? "PENDIENTE" : DataUtil.ObjectStringToBoolean(dr["FLG_APTO"]) == true ? "APTO" : "NO APTO";
                        o_Ficha.FLG_DISPENSA_MEDICA = DataUtil.ObjectStringToBoolean(dr["FLG_DISPENSA_MEDICA"]);
                        o_Ficha.FLG_PERMIT_REV_OTRO_CENTRO_MED = DataUtil.ObjectStringToBoolean(dr["FLG_PERMIT_REV_OTRO_CENTRO_MED"]);
                        o_Ficha.FLG_PERFIL_MEDICO_EVALUADOR = In_Flg_Perfil_Medico_Evaluador;
                        o_Ficha.FLG_PERFIL_MEDICO_AUDITOR = In_Flg_Perfil_Medico_Auditor;
                        o_Ficha.FLG_PERFIL_MEDICO_DGAC = In_Flg_Perfil_Medico_Dgac;
                        o_Ficha.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Ficha.Add(o_Ficha);
                    }

                    cn.Close();
                    return l_Ficha;
                }
            }
        }

        public T_GENM_FICHA_EXAMEN prd_get_ficha_examen(string In_Id_Ficha_Examen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_GET_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Ficha_Examen, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ficha_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Familia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Enfermedad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_FICHA_EXAMEN obj_Ficha_Examen = new T_GENM_FICHA_EXAMEN();
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                        
                        obj_Ficha_Examen.XID_FICHA_EXAMEN = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        obj_Ficha_Examen.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        obj_Ficha_Examen.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        obj_Ficha_Examen.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        obj_Ficha_Examen.FECHA_NACIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_NACIMIENTO"]);
                        obj_Ficha_Examen.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_TIPO_GENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_TIPO_ESTADO_CIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_TIPO_FISICO = CShrapEncryption.EncryptString(dr["ID_TIPO_FISICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_COLOR_OJO = CShrapEncryption.EncryptString(dr["ID_COLOR_OJO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_DEPARTAMENTO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 2), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_PROVINCIA = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 4), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_DISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.FECHA_EXAMEN = DataUtil.ObjectToStringTryParse(dr["FECHA_EXAMEN"]);
                        obj_Ficha_Examen.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        obj_Ficha_Examen.XID_DISTRITO_DOMICILIO = CShrapEncryption.EncryptString(dr["ID_DISTRITO_DOMICILIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Ficha_Examen.TELEFONO = DataUtil.ObjectToStringTryParse(dr["TELEFONO"]);
                        obj_Ficha_Examen.CELULAR = DataUtil.ObjectToStringTryParse(dr["CELULAR"]);
                        obj_Ficha_Examen.TELEFONO_DOMICILIO = DataUtil.ObjectToStringTryParse(dr["TELEFONO_DOMICILIO"]);
                        obj_Ficha_Examen.FAMILIAR_CERCANO = DataUtil.ObjectToStringTryParse(dr["FAMILIAR_CERCANO"]);
                        obj_Ficha_Examen.FAMILIAR_CERCANO = DataUtil.ObjectToStringTryParse(dr["OBS_MEDICINA"]);
                        obj_Ficha_Examen.FECHA_REGLA = DataUtil.ObjectToStringTryParse(dr["FECHA_REGLA"]);
                        obj_Ficha_Examen.FLG_APTO = DataUtil.ObjectToBoolean(dr["FLG_APTO"]);
                        obj_Ficha_Examen.MOTIVO_APTO = DataUtil.ObjectToStringTryParse(dr["MOTIVO_APTO"]);
                        obj_Ficha_Examen.FLG_SUSPENDIDO = DataUtil.ObjectToStringTryParse(dr["FLG_SUSPENDIDO"]);
                        obj_Ficha_Examen.MOTIVO_SUSPENDIDO = DataUtil.ObjectToStringTryParse(dr["MOTIVO_SUSPENDIDO"]);
                        obj_Ficha_Examen.OBS_FARMACO = DataUtil.ObjectToStringTryParse(dr["OBS_FARMACO"]);
                        obj_Ficha_Examen.EDAD = DataUtil.ObjectToIntTryParse(dr["EDAD"]);
                    }

                    List<T_MAE_ENFERMEDAD> l_MAE_ENFERMEDAD = new List<T_MAE_ENFERMEDAD>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ENFERMEDAD o_MAE_ENFERMEDAD = new T_MAE_ENFERMEDAD();
                        o_MAE_ENFERMEDAD.XID_ENFERMEDAD = CShrapEncryption.EncryptString(dr["ID_ENFERMEDAD"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ENFERMEDAD.ID_ENFERMEDAD = Convert.ToInt32(dr["ID_ENFERMEDAD"]);
                        o_MAE_ENFERMEDAD.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_ENFERMEDAD.Add(o_MAE_ENFERMEDAD);
                    }
                    obj_Ficha_Examen.l_T_MAE_ENFERMEDAD = l_MAE_ENFERMEDAD;

                    cn.Close();
                    return obj_Ficha_Examen;
                }
            }
        }

        public T_GENM_FICHA_EXAMEN Prd_Listas_Para_Busqueda(T_GENM_FICHA_EXAMEN o_GENM_FICHA_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_LISTAS_PARA_BUSQUEDA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FICHA_EXAMEN.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Flg_Medico_Auditor", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_GENM_FICHA_EXAMEN.FLG_PERFIL_MEDICO_AUDITOR);
                    cmd.Parameters.Add("Out_Cur_Tipo_Centro_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Motivo_Eva_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_CENTRO_MEDICO = new List<T_MAE_TIPO_CENTRO_MEDICO>();
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_MOTIVO_EVA_LIC = new List<T_MAE_TIPO_MOTIVO_EVA_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CENTRO_MEDICO o_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO();
                        o_MAE_TIPO_CENTRO_MEDICO.ID_TIPO_CENTRO_MEDICO = Convert.ToInt32(dr["ID_TIPO_CENTRO_MEDICO"]);
                        o_MAE_TIPO_CENTRO_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_CENTRO_MEDICO.Add(o_MAE_TIPO_CENTRO_MEDICO);
                        
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_MOTIVO_EVA_LIC o_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();
                        o_MAE_TIPO_MOTIVO_EVA_LIC.ID_TIPO_MOTIVO_EVA_LIC = Convert.ToInt32(dr["ID_TIPO_MOTIVO_EVA_LIC"]);
                        o_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GENM_FICHA_EXAMEN.l_T_MAE_TIPO_MOTIVO_EVA_LIC.Add(o_MAE_TIPO_MOTIVO_EVA_LIC);
                    }

                    cn.Close();
                    return o_GENM_FICHA_EXAMEN;
                }
            }
        }

        public Dictionary<string, object> Prd_Descalificar_Ficha_Examen(string Id_Ficha_Examen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_DESCALIFICAR_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Ficha_Examen, VariablesWeb.AuthKey);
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

        public Dictionary<string, object> Prd_Bloquear_Desbloquear_Revision_Otros_Centros_Medicos(string Id_Ficha_Examen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_ALTERNAR_REV_OTROS_CEN_MED", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Ficha_Examen, VariablesWeb.AuthKey);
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

        public Dictionary<string, object> Prd_Retirar_DM_Ficha_Examen(string Id_Ficha_Examen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_RETIRAR_DM_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Ficha_Examen, VariablesWeb.AuthKey);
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

        public Dictionary<string, object> Prd_Eliminar_Ficha_Examen(string Id_Ficha_Examen, string Id_Pers_Jur_Centro_med)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_ELIMINAR_FICHA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ficha_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Ficha_Examen, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pers_Jur_Centro_Med", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Pers_Jur_Centro_med, VariablesWeb.AuthKey);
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

        public T_GENM_FICHA_EXAMEN Prd_Obtener_Perfil_Usuario(T_GENM_FICHA_EXAMEN o_GENM_FICHA_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_OBTENER_PERFIL_USUARIO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FICHA_EXAMEN.ID_USUARIO_REG;
                    cmd.Parameters.Add("OUT_FLG_MEDICO_EXAMINADOR", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_MEDICO_EVALUADOR", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_MEDICO_AUDITOR", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_MEDICO_DGAC", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_SIGLA_CENTRO_MEDICO", OracleDbType.Varchar2, 20).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    var outFlgMedicoExaminador = cmd.Parameters[1].Value?.ToString()?.Trim();
                    var outFlgMedicoEvaluador = cmd.Parameters[2].Value?.ToString()?.Trim();
                    var outFlgMedicoAuditor = cmd.Parameters[3].Value?.ToString()?.Trim();
                    var outFlgMedicoDgac = cmd.Parameters[4].Value?.ToString()?.Trim();            
                    o_GENM_FICHA_EXAMEN.OUT_FLG_RESULT = cmd.Parameters[1].Value?.ToString()?.Trim() + ", " + cmd.Parameters[2].Value?.ToString()?.Trim() + ", " + cmd.Parameters[3].Value?.ToString()?.Trim() + ", " + cmd.Parameters[4].Value?.ToString()?.Trim() + ", " + cmd.Parameters[5].Value?.ToString()?.Trim() + ", " + cmd.Parameters[6].Value?.ToString()?.Trim() + ": " + cmd.Parameters[7].Value?.ToString()?.Trim();
                    o_GENM_FICHA_EXAMEN.FLG_PERFIL_MEDICO_EXAMINADOR = short.TryParse(outFlgMedicoExaminador, out short result1) ? Convert.ToBoolean(result1) : false;
                    o_GENM_FICHA_EXAMEN.FLG_PERFIL_MEDICO_EVALUADOR = short.TryParse(outFlgMedicoEvaluador, out short result2) ? Convert.ToBoolean(result2) : false;
                    o_GENM_FICHA_EXAMEN.FLG_PERFIL_MEDICO_AUDITOR = short.TryParse(outFlgMedicoAuditor, out short result3) ? Convert.ToBoolean(result3) : false;
                    o_GENM_FICHA_EXAMEN.FLG_PERFIL_MEDICO_DGAC = short.TryParse(outFlgMedicoDgac, out short result4) ? Convert.ToBoolean(result4) : false;
                    o_GENM_FICHA_EXAMEN.SIGLA_CENTRO_MEDICO = cmd.Parameters[4].Value.ToString().Trim();
                    return o_GENM_FICHA_EXAMEN;
                }
            }
        }

        public List<T_GENM_USUARIO> Prd_Lista_Usuarios_Medicos()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_SELECT_USUARIO_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    List<T_GENM_USUARIO> l_GENM_USUARIO = new List<T_GENM_USUARIO>();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_GENM_USUARIO = new T_GENM_USUARIO();
                        o_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        l_GENM_USUARIO.Add(o_GENM_USUARIO);
                    }

                    cn.Close();
                    return l_GENM_USUARIO;
                }
            }
        }
    }
}
