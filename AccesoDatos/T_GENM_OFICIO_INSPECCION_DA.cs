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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_OFICIO_INSPECCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        
        /*Permite listar los registros del oficio inspeccion por el identificador propio del oficio inspeccion*/
        public T_GENM_OFICIO_INSPECCION prd_sel_det_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_oficio_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Oficio_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_INSPECCION obj_TGENM_OFICIO_INSPECCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_INSPECCION = 0;
                        obj_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_REFERENCIA"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.SEGUIMIENTO = Convert.ToInt32(dr["SEGUIMIENTO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO = Convert.ToInt32(dr["NUMERO_OFICIO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO = dr["SIGLAS_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION = DataUtil.ObjectToDateTime(dr["FECHA_INSPECCION"]);
                        obj_TGENM_OFICIO_INSPECCION.FECHA_OFICIO = DataUtil.ObjectToDateTime(dr["FECHA_OFICIO"]);
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_1 = dr["REFERENCIA_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_2 = dr["REFERENCIA_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_3 = dr["REFERENCIA_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_4 = dr["REFERENCIA_4"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_5 = dr["REFERENCIA_5"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_6 = dr["REFERENCIA_6"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COPIA_1 = dr["COPIA_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COPIA_2 = dr["COPIA_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COPIA_3 = dr["COPIA_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_1 = dr["CONSIDERACION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_2 = dr["CONSIDERACION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_1 = dr["CONCLUSION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_2 = dr["CONCLUSION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_3 = dr["CONCLUSION_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO = dr["DESCRIPCION_CARGO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COMENTARIOS = dr["COMENTARIOS"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FECHA_DOC"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO = CShrapEncryption.EncryptString(dr["ID_FIRMA_OFICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO = dr["DIRECCION_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CONCLUSION"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.PARRAFO_1 = dr["PARRAFO_1"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TGENM_OFICIO_INSPECCION;

                }
            }
        }


        /*Permite insertar los registros del oficio inspeccion*/

        public Dictionary<string, object> prd_inserta_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_oficio_inspec", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECTOR.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Seguimiento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.SEGUIMIENTO);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO == null ? o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO : Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);                    
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO;
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COMENTARIOS;
                    cmd.Parameters.Add("In_Referencia_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_1;
                    cmd.Parameters.Add("In_Referencia_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_2;
                    cmd.Parameters.Add("In_Referencia_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_3;
                    cmd.Parameters.Add("In_Referencia_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_4;
                    cmd.Parameters.Add("In_Referencia_5", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_5;
                    cmd.Parameters.Add("In_Referencia_6", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_6;
                    cmd.Parameters.Add("In_Copia_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_1;
                    cmd.Parameters.Add("In_Copia_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_2;
                    cmd.Parameters.Add("In_Copia_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_3;
                    cmd.Parameters.Add("In_Copia_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_4;
                    cmd.Parameters.Add("In_Copia_5", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_5;                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                 

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[37].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[38].Value.ToString().Trim());
                    result.Add("Id_Oficio_Inspeccion", cmd.Parameters[39].Value.ToString().Trim());

                    return result;

                }
            }
        }


        /*Permite insertar los registros del oficio inspeccion*/

        public Dictionary<string, object> prd_inserta_oficio_inspec_base(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_oficio_inspec_Base", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECTOR.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Seguimiento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.SEGUIMIENTO);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO;
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COMENTARIOS;
                    cmd.Parameters.Add("In_Referencia_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_1;
                    cmd.Parameters.Add("In_Referencia_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_2;
                    cmd.Parameters.Add("In_Referencia_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_3;
                    cmd.Parameters.Add("In_Referencia_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_4;
                    cmd.Parameters.Add("In_Referencia_5", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_5;
                    cmd.Parameters.Add("In_Referencia_6", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_6;
                    cmd.Parameters.Add("In_Copia_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_1;
                    cmd.Parameters.Add("In_Copia_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_2;
                    cmd.Parameters.Add("In_Copia_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_3;
                    cmd.Parameters.Add("In_Copia_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_4;
                    cmd.Parameters.Add("In_Copia_5", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_5;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Director", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_DIRECTOR.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                 


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[38].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[39].Value.ToString().Trim());
                    result.Add("Id_Oficio_Inspeccion", cmd.Parameters[40].Value.ToString().Trim());

                    return result;

                }
            }
        }


        /*Permite actualizar los registros del oficio inspeccion*/
        public Dictionary<string, object> prd_actualiza_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_oficio_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECTOR.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);                    
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO;
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COMENTARIOS;
                    cmd.Parameters.Add("In_Referencia_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_1;
                    cmd.Parameters.Add("In_Referencia_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_2;
                    cmd.Parameters.Add("In_Referencia_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_3;
                    cmd.Parameters.Add("In_Referencia_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_4;
                    cmd.Parameters.Add("In_Referencia_5", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_5;
                    cmd.Parameters.Add("In_Referencia_6", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.REFERENCIA_6;
                    cmd.Parameters.Add("In_Copia_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_1;
                    cmd.Parameters.Add("In_Copia_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_2;
                    cmd.Parameters.Add("In_Copia_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_3;
                    cmd.Parameters.Add("In_Copia_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_4;
                    cmd.Parameters.Add("In_Copia_5", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.COPIA_5;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                 
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[36].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[37].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public string prd_dato_Id_Oficio(string Id_inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_Id_Oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Oficio_inspeccion = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Oficio_inspeccion = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return Oficio_inspeccion;

                }
            }
        }

        public string prd_dato_Id_Oficio_Base(string Id_inspeccion_Base)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_Id_Oficio_Base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion_base", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion_Base, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Oficio_inspeccion = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Oficio_inspeccion = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return Oficio_inspeccion;

                }
            }
        }

        public string prd_dato_Id_cordinacion_tec(string Id_inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_Id_Cordinacion_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_cordinacion_tec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string cordinacion_tec = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        cordinacion_tec = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return cordinacion_tec;

                }
            }
        }


        public string prd_dato_Id_Oficio_Reite(string Id_inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_Id_Oficio_Reite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Oficio_inspeccion_reiterativo = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Oficio_inspeccion_reiterativo = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return Oficio_inspeccion_reiterativo;

                }
            }
        }

        public string prd_dato_Numero_Oficio(string oficio_inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_Numero_Oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_oficio_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oficio_inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio_inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string numero_oficio = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        numero_oficio = dr["NUMERO_OFICIO"].ToString().Trim();

                    }

                    cn.Close();
                    return numero_oficio;

                }
            }
        }

        /*PERMITE LISTAR LOS DISCREPANCIAS*/
        public List<T_GEND_OFICIO_DISCREPANCIA> prd_lista_discre_reite(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_lista_discre_reite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Discrepancias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_OFICIO_DISCREPANCIA> l_GEND_OFICIO_DISCREPANCIA = new List<T_GEND_OFICIO_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_OFICIO_DISCREPANCIA o_TGEND_OFICIO_DISCREPANCIA = new T_GEND_OFICIO_DISCREPANCIA();
                        o_TGEND_OFICIO_DISCREPANCIA.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);                       

                        l_GEND_OFICIO_DISCREPANCIA.Add(o_TGEND_OFICIO_DISCREPANCIA);
                    }

                    cn.Close();
                    return l_GEND_OFICIO_DISCREPANCIA;
                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_sel_pag_ver_oficios(string XID_INSPECCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_ver_oficios", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

                        o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XFECHA_OFICIO = dr["XFECHA_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_REFERENCIA = dr["OFICIO_REFERENCIA"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.FLG_VALIDA_OFI = DataUtil.ObjectToStringTryParse(dr["FLG_VALIDA_OFI"]);
                        o_TGENM_OFICIO_INSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }



                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_select_numero_oficio(string XINSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_numero_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XINSPECCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"].ToString().Trim());
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }

                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_ofi_Inspeccion_Base(T_GEND_OFICIO_INSPECCION_BASE o_TGEND_OFICIO_INSPECCION_BASE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_Oficio_Inspec_Base", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_OFICIO_INSPECCION_BASE.XID_OFICIO_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Oficio_Ins_Base_Ref", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_OFICIO_INSPECCION_BASE.XID_OFICIO_INSPECCION_BASE_REF.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion_Base", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_OFICIO_INSPECCION_BASE.XID_INSPECCION_BASE.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_OFICIO_INSPECCION_BASE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_OFICIO_INSPECCION_BASE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_OFICIO_INSPECCION_BASE.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_OFICIO_INSPECCION_BASE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_OFICIO_INSPECCION_BASE.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public List<T_GEND_OFICIO_DISCREPANCIA> prd_detalle_Discrepancias_Base(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_detalle_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(inspeccion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_OFICIO_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GEND_OFICIO_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_OFICIO_DISCREPANCIA o_Genm_Discrepancia = new T_GEND_OFICIO_DISCREPANCIA();
                        o_Genm_Discrepancia.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XID_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XID_ESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString(), VariablesWeb.AuthKey);

                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_sel_pag_ver_ofi_base(string XID_INSPECCION_BASE, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_ver_ofi_base", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Base", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECCION_BASE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

                        o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XFECHA_OFICIO = dr["XFECHA_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_REFERENCIA = dr["OFICIO_REFERENCIA"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.FLG_VALIDA_OFI = DataUtil.ObjectToStringTryParse(dr["FLG_VALIDA_OFI"]);
                        o_TGENM_OFICIO_INSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }



                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_select_numero_oficio_base(string XINSPECCION_BASE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_numero_oficio_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_base", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XINSPECCION_BASE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"].ToString().Trim());
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }

                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

        public string prd_dato_sigla_coordinacion(int In_Anio, string In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_dato_sigla_coordinacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = In_Anio;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_sigla_coordinacion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string dato = cmd.Parameters[2].Value.ToString().Trim();

                    cn.Close();
                    return dato;

                }
            }
        }

        public string prd_oficio_direccion(string In_Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_oficio_direccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_oficio_direccion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string direccion = cmd.Parameters[1].Value.ToString().Trim();

                    cn.Close();
                    return direccion;

                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_sel_firma_ds(string In_Id_Coordinacion_Tecnica, int In_Id_Inspector, int In_Id_Director_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_firma_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Inspector);
                    cmd.Parameters.Add("In_Id_Director", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Director_DSA;
                    cmd.Parameters.Add("Out_Cur_Firma_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_Genm_Oficio_inspeccion = new T_GENM_OFICIO_INSPECCION();
                        o_Genm_Oficio_inspeccion.ID_FIRMA_OFICIO = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString().Trim());
                        o_Genm_Oficio_inspeccion.NOMBRE_CARGO = dr["NOM_CARGO"].ToString().Trim();
                        o_Genm_Oficio_inspeccion.XID_FIRMA_OFICIO = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        l_Genm_Oficio_inspeccion.Add(o_Genm_Oficio_inspeccion);
                    }

                    cn.Close();
                    return l_Genm_Oficio_inspeccion;
                }
            }
        }

        public List<T_GENM_CARGO> prd_sel_cargo_firma_ds(string In_Id_Coordinacion_Tecnica, int In_Id_CargoDSA, int In_Id_CargoAvsec, int In_Id_Inspector, int In_Id_IPM, int In_Id_IPO, int In_Id_Cargo_AVSEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_cargo_firma_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Cargo_DSA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_CargoDSA);
                    cmd.Parameters.Add("In_Cargo_Avsec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_CargoAvsec);
                    cmd.Parameters.Add("In_Cargo_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Inspector);
                    cmd.Parameters.Add("Id_Cargo_IPM", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_IPM);
                    cmd.Parameters.Add("Id_Cargo_IPO", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_IPO);
                    cmd.Parameters.Add("In_Cargo_CT_Avsec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Cargo_AVSEC);
                    cmd.Parameters.Add("Out_Cur_Firma_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CARGO> l_Genm_Cargo = new List<T_GENM_CARGO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CARGO o_Genm_Oficio_inspeccion = new T_GENM_CARGO();
                        o_Genm_Oficio_inspeccion.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"].ToString().Trim());
                        o_Genm_Oficio_inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Oficio_inspeccion.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString(), VariablesWeb.AuthKey);
                        l_Genm_Cargo.Add(o_Genm_Oficio_inspeccion);
                    }

                    cn.Close();
                    return l_Genm_Cargo;
                }
            }
        }

        public string prd_sel_inspecciones_avsec(string XID_OFICO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_inspecciones_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_OFICO_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Inspeccion_Avsec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',').TrimStart(',');

                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_sel_ver_oficios_avsec(string XID_INSPECCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_ver_oficios_avsec", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

                        o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XFECHA_OFICIO = dr["XFECHA_OFICIO"].ToString();
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_REFERENCIA = dr["OFICIO_REFERENCIA"].ToString();
                        o_TGENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_OFICIO_INSPECCION.FLG_VALIDA_OFI = DataUtil.ObjectToStringTryParse(dr["FLG_VALIDA_OFI"]);
                        o_TGENM_OFICIO_INSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }



                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

        public string prd_dato_Id_Ofi_Reite_Avse(string Id_inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_dato_Id_Ofi_Reite_Avse", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Oficio_inspeccion_reiterativo = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Oficio_inspeccion_reiterativo = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return Oficio_inspeccion_reiterativo;

                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_select_num_oficio_avsec(string XINSPECCION_AVSEC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_num_oficio_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XINSPECCION_AVSEC.Trim();
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"].ToString().Trim());
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_OFICIO_INSPECCION.Add(o_TGENM_OFICIO_INSPECCION);
                    }

                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

        public List<T_GEND_OFICIO_DISCREPANCIA> prd_list_dis_reite_avsec(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_list_dis_reite_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = inspeccion.Trim();
                    cmd.Parameters.Add("Out_Cur_Discrepancias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_OFICIO_DISCREPANCIA> l_GEND_OFICIO_DISCREPANCIA = new List<T_GEND_OFICIO_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_OFICIO_DISCREPANCIA o_TGEND_OFICIO_DISCREPANCIA = new T_GEND_OFICIO_DISCREPANCIA();
                        o_TGEND_OFICIO_DISCREPANCIA.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_OFICIO_DISCREPANCIA.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GEND_OFICIO_DISCREPANCIA.Add(o_TGEND_OFICIO_DISCREPANCIA);
                    }

                    cn.Close();
                    return l_GEND_OFICIO_DISCREPANCIA;
                }
            }
        }

        public T_GENM_OFICIO_INSPECCION prd_rpt_oficio_plan_vigilancia(string XID_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_rpt_PV_Oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_OFICIO_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ofi_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dis_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_OFICIO_INSPECCION o_T_GENM_OFICO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                    o_T_GENM_OFICO_INSPECCION.l_GENM_DISCREPANCIA = new List<T_GENM_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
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
                        o_T_GENM_OFICO_INSPECCION.XID_DIRECCION_COORDINACION = dr["DESCRIPCION_COORDINACION"].ToString();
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
                        o_T_GENM_OFICO_INSPECCION.PARRAFO_1 = dr["PARRAFO_1"].ToString();

                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DISCREPANCIA o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                        o_GENM_DISCREPANCIA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_GENM_DISCREPANCIA.DESCRIPCION_COORDINACION = dr["DESCRIPCION_COORDINACION"].ToString();
                        o_GENM_DISCREPANCIA.NUM_ORDEN = dr["ORDEN"].ToString();
                        o_GENM_DISCREPANCIA.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_GENM_DISCREPANCIA.DESCRIPCION_NORMA = dr["DESCRIPCION_NORMA"].ToString();
                        o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_GENM_DISCREPANCIA.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_DISCREPANCIA.VALOR_FECHA = dr["VALOR_FECHA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.l_GENM_DISCREPANCIA.Add(o_GENM_DISCREPANCIA);
                    }


                    cn.Close();

                    return o_T_GENM_OFICO_INSPECCION;
                }
            }
        }

        public T_GENM_OFICIO_INSPECCION prd_rpt_PV_Oficio_AVSEC(string XID_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_rpt_PV_Oficio_AVSEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_OFICIO_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ofi_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dis_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_OFICIO_INSPECCION o_T_GENM_OFICO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                    o_T_GENM_OFICO_INSPECCION.l_GENM_DISCREPANCIA = new List<T_GENM_DISCREPANCIA>();
                    o_T_GENM_OFICO_INSPECCION.l_GENM_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_OFICO_INSPECCION.DESC_ANIO = dr["DESC_ANIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESC_DECENIO = dr["DESC_DECENIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XFECHA_OFICIO = dr["FECHA_OFICIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.SIGLAS_OFICIO = dr["SIGLAS"].ToString();
                        o_T_GENM_OFICO_INSPECCION.NOMBRE_COMPLETO_CONTACTO = dr["NOMBRE_COMPLETO_CONTACTO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESCRIPCION_CARGO_CONTACTO = dr["DESCRIPCION_CARGO_CONTACTO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESCRIPCION_ACRONIMO = dr["DESCRIPCION_ACRONIMO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DIRECCION_OFICIO = dr["DIRECCION_OFICIO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.DESCRIPCION_TIPO_INSPECCION = dr["DES_INSPECCIONES"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XREFERENCIA = dr["REFERENCIA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CUERPO = dr["CUERPO"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CONCLUSION_1 = dr["CONCLUSION_1"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CONCLUSION_2 = dr["CONCLUSION_2"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CONCLUSION_3 = dr["CONCLUSION_3"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO_FIRMA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XID_DIRECCION_COORDINACION = dr["DESCRIPCION_COORDINACION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.NUMERO_OFICIO_REFERENCIA = dr["OFICIO_REF"].ToString();
                        o_T_GENM_OFICO_INSPECCION.VALIDACION = dr["VALIDACION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.CARGO_FIRMA_2 = dr["CARGO_FIRMA_2"].ToString();
                        o_T_GENM_OFICO_INSPECCION.XID_CARGO_FIRMA = dr["CARGO_FIRMA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ABREV_NOMBRE = dr["ABREV_NOMBRE"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ABREV_FECHA = dr["ABREV_FECHA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.REFERENCIA_5 = dr["OFI_EMP_TINSP"].ToString();
                        o_T_GENM_OFICO_INSPECCION.COPIA = dr["COPIA"].ToString();
                        o_T_GENM_OFICO_INSPECCION.ABREV_COORDI = dr["ABREVIATURA_COORDINACION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.REFERENCIA_6 = dr["ARCHIVO"].ToString();
                        
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DISCREPANCIA o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                        o_GENM_DISCREPANCIA.NUM_ORDEN = dr["ORDEN"].ToString();
                        o_GENM_DISCREPANCIA.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_GENM_DISCREPANCIA.DESCRIPCION_NORMA = dr["DESCRIPCION_NORMA"].ToString();
                        o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_GENM_DISCREPANCIA.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_DISCREPANCIA.VALOR_FECHA = dr["VALOR_FECHA"].ToString();
                        o_GENM_DISCREPANCIA.ID_TIPO_INSP_AVSEC = Convert.ToInt32(dr["ID_TIPO_INSPECCION_AVSEC"]);
                        o_GENM_DISCREPANCIA.DES_TIPO_INSP_AVSEC = dr["DES_TIPO_INSPECCION_AVSEC"].ToString();
                        o_T_GENM_OFICO_INSPECCION.l_GENM_DISCREPANCIA.Add(o_GENM_DISCREPANCIA);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_GENM_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION();
                        o_GENM_TIPO_INSPECCION.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_GENM_TIPO_INSPECCION.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.l_GENM_TIPO_INSPECCION.Add(o_GENM_TIPO_INSPECCION);
                    }


                    cn.Close();

                    return o_T_GENM_OFICO_INSPECCION;
                }
            }
        }

        public T_GENM_OFICIO_INSPECCION prd_rpt_PV_Oficio_BASE(string XID_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_rpt_PV_Oficio_BASE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_OFICIO_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ofi_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Dis_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_OFICIO_INSPECCION o_T_GENM_OFICO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                    o_T_GENM_OFICO_INSPECCION.l_GENM_DISCREPANCIA = new List<T_GENM_DISCREPANCIA>();
                    o_T_GENM_OFICO_INSPECCION.l_GENM_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();
                    o_T_GENM_OFICO_INSPECCION.l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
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
                        o_T_GENM_OFICO_INSPECCION.XID_DIRECCION_COORDINACION = dr["DESCRIPCION_COORDINACION"].ToString();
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
                        o_T_GENM_OFICO_INSPECCION.XID_OFICIO_INSPECCION = XID_OFICIO_INSPECCION;

                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DISCREPANCIA o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                        o_GENM_DISCREPANCIA.NUM_ORDEN = dr["ORDEN"].ToString();
                        o_GENM_DISCREPANCIA.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_GENM_DISCREPANCIA.DESCRIPCION_NORMA = dr["DESCRIPCION_NORMA"].ToString();
                        o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_GENM_DISCREPANCIA.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_DISCREPANCIA.VALOR_FECHA = dr["VALOR_FECHA"].ToString();
                        o_GENM_DISCREPANCIA.ID_TIPO_INSP_AVSEC = Convert.ToInt32(dr["ID_TIPO_INSPECCION_AVSEC"]);
                        o_GENM_DISCREPANCIA.DES_TIPO_INSP_AVSEC = dr["DES_TIPO_INSPECCION_AVSEC"].ToString();
                        o_GENM_DISCREPANCIA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_T_GENM_OFICO_INSPECCION.l_GENM_DISCREPANCIA.Add(o_GENM_DISCREPANCIA);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_GENM_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION();
                        o_GENM_TIPO_INSPECCION.ID_TIPO_INSPECCION = Convert.ToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_GENM_TIPO_INSPECCION.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_GENM_TIPO_INSPECCION.XID_COORDITECGIRO_TIPINSPEC = dr["ABREV_NOMBRE_INS"].ToString();
                        o_T_GENM_OFICO_INSPECCION.l_GENM_TIPO_INSPECCION.Add(o_GENM_TIPO_INSPECCION);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_GENM_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_GENM_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_GENM_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_T_GENM_OFICO_INSPECCION.l_GENM_COORDINACION_TECNICA.Add(o_GENM_TECNICA);
                    }

                    cn.Close();

                    return o_T_GENM_OFICO_INSPECCION;
                }
            }
        }

        public string prd_fecha_Oficio_Base(string Id_inspeccion_Base)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_fecha_Oficio_Base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Base", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion_Base, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Var_Fecha", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string Fecha_Oficio_inspeccion = "";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    Fecha_Oficio_inspeccion = cmd.Parameters[1].Value.ToString().Trim(); 
                        
                    cn.Close();
                    return Fecha_Oficio_inspeccion;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_fech_discrep(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_fech_discrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_nro_doc_discrep(string Id_Oficio_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_nro_doc_discrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Oficio_Inspeccion.Trim(), VariablesWeb.AuthKey));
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

        public string prd_get_Numero_Oficio_PV(string Id_inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_get_Numero_Oficio_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_inspeccion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string numero_ofi_inspeccion = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        numero_ofi_inspeccion = dr["NUMERO_OFICIO"].ToString().Trim();

                    }

                    cn.Close();
                    return numero_ofi_inspeccion;

                }
            }
        }

        public T_GENM_OFICIO_INSPECCION prd_get_datos_oficio(string Id_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_datos_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Actividad.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Sigla_Coordinacion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Oficio_Direccion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Acronimo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Num_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Asociado", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ciudad_Avsec", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_INSPECCION o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

                    
                    o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = cmd.Parameters[1].Value.ToString().Trim();
                    o_T_GENM_OFICIO_INSPECCION.DIRECCION_OFICIO = cmd.Parameters[2].Value.ToString().Trim();
                    o_T_GENM_OFICIO_INSPECCION.FLG_ASOCIADO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim()));
                    o_T_GENM_OFICIO_INSPECCION.DES_CIUDAD = cmd.Parameters[9].Value.ToString().Trim();

                    List<T_MAE_ACRONIMO> l_MAE_ACRONIMO = new List<T_MAE_ACRONIMO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ACRONIMO o_TMAE_ACRONIMO = new T_MAE_ACRONIMO();
                        o_TMAE_ACRONIMO.XID_ACRONIMO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ACRONIMO.ID_ACRONIMO = DataUtil.ObjectToIntTryParse(dr["ID_ACRONIMO"]);
                        o_TMAE_ACRONIMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ACRONIMO.Add(o_TMAE_ACRONIMO);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_MAE_ACRONIMO = l_MAE_ACRONIMO;

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(dr["ID_CONTACTO"]);
                        o_TGENM_CONTACTO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = l_GENM_CONTACTO;

                    List<T_GENM_FIRMA_RESPONSABLE_DGAC> l_GENM_FIRMA = new List<T_GENM_FIRMA_RESPONSABLE_DGAC>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_FIRMA_RESPONSABLE_DGAC o_Genm_Firma = new T_GENM_FIRMA_RESPONSABLE_DGAC();
                        o_Genm_Firma.ID_FIRMA_RESPONSABLE_DGAC = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString().Trim());
                        o_Genm_Firma.DESCRIPCION = dr["NOM_CARGO"].ToString().Trim();
                        o_Genm_Firma.XID_FIRMA_RESPONSABLE_DGAC = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        l_GENM_FIRMA.Add(o_Genm_Firma);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_GENM_FIRMA_RESPONSABLE_DGAC = l_GENM_FIRMA;

                    List<T_GENM_CARGO> l_Genm_Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_CARGO o_Genm_Cargo = new T_GENM_CARGO();
                        o_Genm_Cargo.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"].ToString().Trim());
                        o_Genm_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString(), VariablesWeb.AuthKey);
                        l_Genm_Cargo.Add(o_Genm_Cargo);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_GENM_CARGO = l_Genm_Cargo;

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_NUMERO_OFICIO = new List<T_GENM_OFICIO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"].ToString().Trim());
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_NUMERO_OFICIO.Add(o_TGENM_OFICIO_INSPECCION);
                    }
                    o_T_GENM_OFICIO_INSPECCION.l_Numero_Oficio = l_GENM_NUMERO_OFICIO;

                    cn.Close();
                    return o_T_GENM_OFICIO_INSPECCION;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_oficio_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_oficio_lista", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_DIRECCION_COORDINACION);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Seguimiento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.SEGUIMIENTO);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO == null ? o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO : Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.COMENTARIOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                    /*Datos de la Discrepancia*/
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();
                    cmd.Parameters.Add("In_Xml_Oficio_Discrep", OracleDbType.XmlType, ParameterDirection.Input).Value = xOficioDiscrepancia.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Oficio_Inspeccion", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_oficio_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualiza_oficio_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_DIRECCION_COORDINACION);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.COMENTARIOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                    /*Datos de la Discrepancia*/
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();
                    cmd.Parameters.Add("In_Xml_Oficio_Discrep", OracleDbType.XmlType, ParameterDirection.Input).Value = xOficioDiscrepancia.ToString();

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

        public T_GENM_OFICIO_INSPECCION prd_detalle_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_detalle_oficio_inspec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Oficio_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Num_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Referencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_INSPECCION obj_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                        
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_INSPECCION = 0;
                        obj_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_CONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_REFERENCIA"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.SEGUIMIENTO = Convert.ToInt32(dr["SEGUIMIENTO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO = Convert.ToInt32(dr["NUMERO_OFICIO"].ToString().Trim());
                        obj_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO = dr["SIGLAS_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION = DataUtil.ObjectToDateTime(dr["FECHA_INSPECCION"]);
                        obj_TGENM_OFICIO_INSPECCION.FECHA_OFICIO = DataUtil.ObjectToDateTime(dr["FECHA_OFICIO"]);
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_1 = dr["REFERENCIA_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_2 = dr["REFERENCIA_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_3 = dr["REFERENCIA_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_4 = dr["REFERENCIA_4"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_5 = dr["REFERENCIA_5"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.REFERENCIA_6 = dr["REFERENCIA_6"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COPIA_1 = dr["COPIA_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COPIA_2 = dr["COPIA_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COPIA_3 = dr["COPIA_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_1 = dr["CONSIDERACION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONSIDERACION_2 = dr["CONSIDERACION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_1 = dr["CONCLUSION_1"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_2 = dr["CONCLUSION_2"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.CONCLUSION_3 = dr["CONCLUSION_3"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO = dr["DESCRIPCION_CARGO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.COMENTARIOS = dr["COMENTARIOS"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FECHA_DOC"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO = CShrapEncryption.EncryptString(dr["ID_FIRMA_OFICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO = dr["DIRECCION_OFICIO"].ToString().Trim();
                        obj_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CONCLUSION"].ToString().Trim()));
                        obj_TGENM_OFICIO_INSPECCION.PARRAFO_1 = dr["PARRAFO_1"].ToString().Trim();
                    }

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_NUMERO_OFICIO = new List<T_GENM_OFICIO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_NUMERO_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        o_NUMERO_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"].ToString().Trim());
                        o_NUMERO_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_NUMERO_OFICIO.Add(o_NUMERO_OFICIO_INSPECCION);
                    }
                    obj_TGENM_OFICIO_INSPECCION.l_Numero_Oficio = l_GENM_NUMERO_OFICIO;

                    List<int> l_Referencia = new List<int>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_Referencia = new T_GENM_OFICIO_INSPECCION();
                        o_Referencia.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_REFERENCIA"].ToString().Trim());
                        l_Referencia.Add(o_Referencia.ID_OFICIO_REFERENCIA);
                    }
                    obj_TGENM_OFICIO_INSPECCION.ID_OFICIO_REF = l_Referencia;

                    cn.Close();
                    return obj_TGENM_OFICIO_INSPECCION;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_oficio_base_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_oficio_base_lista", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Seguimiento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.PASO);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO == null ? o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO : Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);                    
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.COMENTARIOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                    /*Datos de la Discrepancia*/
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Oficio_Inspeccion", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_update_oficio_base_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_oficio_base_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);                    
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.COMENTARIOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    /*Datos de la Discrepancia*/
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

        public Dictionary<string, object> prd_update_flg_oficio(T_GENM_OFICIO_INSPECCION o_Genm_Oficio_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_flg_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Oficio_Inspeccion.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);                    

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

        public Dictionary<string, object> prd_inserta_ofi_avsec_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia, string Var_Dato_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_ofi_avsec_lista", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Oficio_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_DIRECCION_COORDINACION);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Seguimiento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.SEGUIMIENTO);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO == null ? o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO : Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.COMENTARIOS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_INSPECCION.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                    /*Datos de la Discrepancia*/
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();
                    cmd.Parameters.Add("In_Xml_Oficio_Discrep", OracleDbType.XmlType, ParameterDirection.Input).Value = xOficioDiscrepancia.ToString();
                    cmd.Parameters.Add("In_Id_Inspecciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = Var_Dato_Inspeccion;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Oficio_Inspeccion", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_ofi_avsec_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia, string Var_Dato_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualiza_ofi_avsec_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO);
                    cmd.Parameters.Add("In_Id_Oficio_Referencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FECHA_OFICIO;
                    cmd.Parameters.Add("In_Consideracion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_1;
                    cmd.Parameters.Add("In_Consideracion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONSIDERACION_2;
                    cmd.Parameters.Add("In_Conlusion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_1;
                    cmd.Parameters.Add("In_Conlusion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_2;
                    cmd.Parameters.Add("In_Conlusion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.CONCLUSION_3;
                    cmd.Parameters.Add("In_Descripcion_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.DESCRIPCION_CARGO);
                    cmd.Parameters.Add("In_Siglas_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.SIGLAS_OFICIO;
                    cmd.Parameters.Add("In_Comentarios", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_OFICIO_INSPECCION.COMENTARIOS);
                    cmd.Parameters.Add("In_Id_Acronimo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_ACRONIMO_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_PERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CONTACTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Fecha_Doc", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_FECHA_DOC).ToString();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_DIRECCION_COORDINACION);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_OFICIO_INSPECCION.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Direccion_Oficio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.DIRECCION_OFICIO.Trim();
                    cmd.Parameters.Add("In_Id_Firma_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_FIRMA_OFICIO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OFICIO_INSPECCION.XID_CARGO_FIRMA.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Conclusion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_OFICIO_INSPECCION.FLG_CONCLUSION).ToString();
                    cmd.Parameters.Add("In_Parrafo_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OFICIO_INSPECCION.PARRAFO_1;
                    /*Datos de la Discrepancia*/
                    cmd.Parameters.Add("In_Xml_Oficio_Referencia", OracleDbType.XmlType, ParameterDirection.Input).Value = xReferenciaOficio.ToString();
                    cmd.Parameters.Add("In_Xml_Oficio_Discrep", OracleDbType.XmlType, ParameterDirection.Input).Value = xOficioDiscrepancia.ToString();
                    cmd.Parameters.Add("In_Id_Inspecciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = Var_Dato_Inspeccion;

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

        public T_GENM_OFICIO_INSPECCION prd_get_oficio_no_prog(int Id_Coordinacion_Tecnica, string In_Anio, int In_Id_Persona_Juridica, int In_Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_oficio_no_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinacion_Tecnica);
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Anio);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Persona_Juridica);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Id_Ciudad);
                    cmd.Parameters.Add("Out_Sigla_Coordinacion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Oficio_Direccion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Acronimo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Num_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Asociado", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ciudad_Avsec", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OFICIO_INSPECCION o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();


                    o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = cmd.Parameters[4].Value.ToString().Trim();
                    o_T_GENM_OFICIO_INSPECCION.DIRECCION_OFICIO = cmd.Parameters[5].Value.ToString().Trim();
                    o_T_GENM_OFICIO_INSPECCION.FLG_ASOCIADO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim()));
                    o_T_GENM_OFICIO_INSPECCION.DES_CIUDAD = cmd.Parameters[12].Value.ToString().Trim();

                    List<T_MAE_ACRONIMO> l_MAE_ACRONIMO = new List<T_MAE_ACRONIMO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ACRONIMO o_TMAE_ACRONIMO = new T_MAE_ACRONIMO();
                        o_TMAE_ACRONIMO.XID_ACRONIMO = CShrapEncryption.EncryptString(dr["ID_ACRONIMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ACRONIMO.ID_ACRONIMO = DataUtil.ObjectToIntTryParse(dr["ID_ACRONIMO"]);
                        o_TMAE_ACRONIMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ACRONIMO.Add(o_TMAE_ACRONIMO);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_MAE_ACRONIMO = l_MAE_ACRONIMO;

                    List<T_GENM_CONTACTO> l_GENM_CONTACTO = new List<T_GENM_CONTACTO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_CONTACTO o_TGENM_CONTACTO = new T_GENM_CONTACTO();
                        o_TGENM_CONTACTO.XCONTACTO = CShrapEncryption.EncryptString(dr["ID_CONTACTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CONTACTO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(dr["ID_CONTACTO"]);
                        o_TGENM_CONTACTO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_GENM_CONTACTO.Add(o_TGENM_CONTACTO);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = l_GENM_CONTACTO;

                    List<T_GENM_FIRMA_RESPONSABLE_DGAC> l_GENM_FIRMA = new List<T_GENM_FIRMA_RESPONSABLE_DGAC>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_FIRMA_RESPONSABLE_DGAC o_Genm_Firma = new T_GENM_FIRMA_RESPONSABLE_DGAC();
                        o_Genm_Firma.ID_FIRMA_RESPONSABLE_DGAC = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString().Trim());
                        o_Genm_Firma.DESCRIPCION = dr["NOM_CARGO"].ToString().Trim();
                        o_Genm_Firma.XID_FIRMA_RESPONSABLE_DGAC = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        l_GENM_FIRMA.Add(o_Genm_Firma);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_GENM_FIRMA_RESPONSABLE_DGAC = l_GENM_FIRMA;

                    List<T_GENM_CARGO> l_Genm_Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_CARGO o_Genm_Cargo = new T_GENM_CARGO();
                        o_Genm_Cargo.ID_CARGO = Convert.ToInt32(dr["ID_CARGO"].ToString().Trim());
                        o_Genm_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString(), VariablesWeb.AuthKey);
                        l_Genm_Cargo.Add(o_Genm_Cargo);
                    }
                    o_T_GENM_OFICIO_INSPECCION.T_GENM_CARGO = l_Genm_Cargo;

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_NUMERO_OFICIO = new List<T_GENM_OFICIO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                        o_TGENM_OFICIO_INSPECCION.ID_OFICIO_REFERENCIA = Convert.ToInt32(dr["ID_OFICIO_INSPECCION"].ToString().Trim());
                        o_TGENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = dr["NUMERO_OFICIO"].ToString().Trim();
                        l_GENM_NUMERO_OFICIO.Add(o_TGENM_OFICIO_INSPECCION);
                    }
                    o_T_GENM_OFICIO_INSPECCION.l_Numero_Oficio = l_GENM_NUMERO_OFICIO;

                    cn.Close();
                    return o_T_GENM_OFICIO_INSPECCION;

                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_pag_oficio_avsec(int Id_CT, int Id_Ano, int Id_Oficio, int Id_Persona_Juridica, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_pag_oficio_avsec", cn))
                {
                    //string Numero_Oficio = In_Numero_Oficio.Equals(string.Empty) == true ? "0" : In_Numero_Oficio;

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Oficio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Oficio;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    List<T_GENM_OFICIO_INSPECCION> l_Genm_Oficio_Inspeccion = new List<T_GENM_OFICIO_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Oficio_Inspeccion.Add(
                            new T_GENM_OFICIO_INSPECCION()
                            {
                                ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION"]),
                                XID_OFICIO_INSPECCION = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_OFICIO_INSPECCION"].ToString(), VariablesWeb.AuthKey)),
                                DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO"]),
                                NUMERO_OFICIO_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]),
                                DES_CIUDAD = DataUtil.ObjectToStringTryParse(dr["LUGAR"]),
                                DES_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["EMPRESA"]),
                                DES_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]),
                                DES_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]),
                                DES_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]),
                                XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]),
                                DES_TIPO_ACTIVIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_ACTIVIDAD"]),
                                ID_ESTADO_PAC_DS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PAC_DS"]),
                                DESC_ESTADO_PAC = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_PAC"]),
                                ANO_GENERADO_PAC = DataUtil.ObjectToStringTryParse(dr["ANO_GENERADO"]),
                                NUM_GENERADO_PAC = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]),
                                ID_PAC_DS = DataUtil.ObjectToIntTryParse(dr["ID_PAC_DS"]),
                                ABREV_FECHA = DataUtil.ObjectToStringTryParse(dr["FECHA_APROBACION"])
                            }
                        );
                    }

                    cn.Close();
                    return l_Genm_Oficio_Inspeccion;
                }
            }
        }

        public List<T_GENM_OFICIO_INSPECCION> prd_get_nro_oficio(int Id_Persona_Juridica, int Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_get_nro_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OFICIO_INSPECCION> l_GENM_OFICIO_INSPECCION = new List<T_GENM_OFICIO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_Oficio = new T_GENM_OFICIO_INSPECCION();
                        o_Oficio.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION"]);
                        o_Oficio.NUM_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]);
                        l_GENM_OFICIO_INSPECCION.Add(o_Oficio);
                    }

                    cn.Close();
                    return l_GENM_OFICIO_INSPECCION;
                }
            }
        }

    }
}
