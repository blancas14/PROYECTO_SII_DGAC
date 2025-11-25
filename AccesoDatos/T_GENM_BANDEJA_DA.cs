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
    public class T_GENM_BANDEJA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar el primer paso en la bandeja de envio*/
        public Dictionary<string, object> prd_inserta_paso_uno_bandeja(T_GENM_BANDEJA o_TGENM_BANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_paso_uno_bandeja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_BANDEJA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idpersonajuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_BANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_BANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_BANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_BANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_BANDEJA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_paso_uno_bandeja_PADM(T_GENM_BANDEJA o_TGENM_BANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_paso_uno_PADM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_BANDEJA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Idpersonajuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_BANDEJA.XIDPERSONAJURIDICA, VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_BANDEJA.XIDPERSONAJURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_BANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_BANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_BANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_BANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_BANDEJA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    return result;

                }
            }
        }

        /*Permite listar los registros de la bandeja en general*/
        public List<T_GENM_BANDEJA> prd_select_bandeja(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);                    
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);                    
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJA = new T_GENM_BANDEJA();                        
                        o_TGENM_BANDEJA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_BANDEJA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJA.XDESRAP = dr["RAP"].ToString().Trim();
                        l_GENM_BANDEJA.Add(o_TGENM_BANDEJA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA;
                }
            }
        }

        /*Permite listar los registros de la bandeja de la empresa*/
        public List<T_GENM_BANDEJA> prd_select_bandeja_empresa(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandejaempresa", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                   

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_IdUsuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    //cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_BandejaEmpresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }
        /*Permite listar los registros de la bandeja de la empresa internacional*/
        public List<T_GENM_BANDEJA> prd_select_bandeja_empresa_i(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_empresa_i", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_IdUsuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    //cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_BandejaEmpresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }
               
        public List<T_GENM_BANDEJA> prd_select_aero_emp_certi(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_aero_emp_certi", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("Out_Cur_AsigInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        public List<T_GENM_BANDEJA> prd_select_bandeja_emp_comp(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_emp_comp", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdUsuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    //cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_BandejaEmpresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        /*Permite listar los registros de la bandeja de la empresa externa*/
        public T_GENM_BANDEJA prd_select_bandeja_juridica(T_GENM_BANDEJA o_T_GENM_BANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_band_jurid", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XUSUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("Out_Cur_Fabricantepa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_BANDEJA obj_TGENM_BANDEJA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_BANDEJA = new T_GENM_BANDEJA();
                        obj_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();                        
                    }

                    cn.Close();
                    return obj_TGENM_BANDEJA;

                }
            }
        }

        /*Permite listar los registros de la bandeja de la empresa*/
        public List<T_GENM_BANDEJA> prd_select_registro_pa(string rdbEnvio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_registro_pa", cn))
                {

                    //string PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Usuario_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = rdbEnvio.Trim();
                    //cmd.Parameters.Add("In_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL;                     
                    cmd.Parameters.Add("Out_Cur_RegistroPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                 
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJA.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJA.XSITUACIONBANDEJA = Convert.ToInt32(dr["ID_SITUACION_BANDEJA"]);
                        l_GENM_BANDEJA.Add(o_TGENM_BANDEJA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA;
                }
            }
        }

        public List<T_GENM_BANDEJA> prd_select_registro_padm(string rdbEnvio, string txtRazonSocial, string objMatricula)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_registro_padm", cn))
                {
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Usuario_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = rdbEnvio.Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = objMatricula.ToUpper().Trim();
                    //cmd.Parameters.Add("In_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL;                     
                    cmd.Parameters.Add("Out_Cur_RegistroPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJA.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJA.XSITUACIONBANDEJA = Convert.ToInt32(dr["ID_SITUACION_BANDEJA"]);
                        l_GENM_BANDEJA.Add(o_TGENM_BANDEJA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA;
                }
            }
        }

        /*Permite listar los registros para la asignacion del inspector*/
        public List<T_GENM_BANDEJA> prd_select_asig_inspector(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Tipo_Asignacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_asig_inspector", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOASIGNACIONX = filtro_Tipo_Asignacion.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Asignacion.ToString().Trim(), VariablesWeb.AuthKey);


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtRazonSocial.Trim().ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Tipoasignacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOASIGNACIONX);                    
                    cmd.Parameters.Add("Out_Cur_AsigInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJA.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJA.XTIPOASIGNACION = Convert.ToInt32(dr["ID_TIPO_ASIGNACION"].ToString().Trim());
                        o_TGENM_BANDEJA.XINSPECCION = Convert.ToInt32(dr["ESTADO_INSPECCION"].ToString().Trim());
                        o_TGENM_BANDEJA.XDESCRIPINSPECCION = dr["DESCRIP_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_BANDEJA.Add(o_TGENM_BANDEJA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA;
                }
            }
        }
        /*Permite listar los registros del coordinador tecnico*/
        public List<T_GENM_BANDEJA> prd_select_informacion_ct()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_informacion_ct", cn))
                {
                    


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    //cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_InformacionCT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_INFORMACION = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_INFORMACION = new T_GENM_BANDEJA();
                        o_TGENM_INFORMACION.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_INFORMACION.XCOUNT = Convert.ToInt32(dr["NRO_REGISTROS"]);
                        //o_TGENM_INFORMACION.XTOTAL = Convert.ToInt32(dr["TOTAL"]);
                        l_GENM_INFORMACION.Add(o_TGENM_INFORMACION);
                    }

                    cn.Close();
                    return l_GENM_INFORMACION;
                }
            }
        }

        /*Permite alertar al coordinador tecnico sobre los registros pendientes */
        public List<T_GENM_BANDEJA> prd_alerta_informacion_ct()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_alerta_informacion_ct", cn))
                {



                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_AlertaInformacionCT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_ALERTAINFORMACION = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_ALERTAINFORMACION = new T_GENM_BANDEJA();
                        o_TGENM_ALERTAINFORMACION.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_ALERTAINFORMACION.XCOUNT = Convert.ToInt32(dr["NRO_REGISTROS"]);
                        l_GENM_ALERTAINFORMACION.Add(o_TGENM_ALERTAINFORMACION);
                    }

                    cn.Close();
                    return l_GENM_ALERTAINFORMACION;
                }
            }
        }

        
        public List<T_GENM_BANDEJA> prd_select_informacion_email()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_informacion_email", cn))
                {

                    //string PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idusuario", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("Out_Cur_Informacionemail", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMAIL = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMAIL = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMAIL.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMAIL.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMAIL.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMAIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_BANDEJAEMAIL.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMAIL.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMAIL.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMAIL.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAEMAIL.FLG_ESTADO = dr["FLG_ESTADO"].ToString().Trim();
                        l_GENM_BANDEJAEMAIL.Add(o_TGENM_BANDEJAEMAIL);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMAIL;
                }
            }
        }
        /*Permite paginar los registros de la bandeja de la empresas*/
        public List<T_GENM_BANDEJA> prd_select_bandeja_empresas(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_empresas", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                   // string MATRICULA = txtMatricula.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtMatricula.ToString().Trim().ToUpper(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_BandejaEmpresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }
        
        /*Permite paginar los registros para la asignación de los inspectores*/
        public List<T_GENM_BANDEJA> prd_select_asigna_inspectores(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Tipo_Asignacion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_asigna_inspectores", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOASIGNACIONX = filtro_Tipo_Asignacion.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Asignacion.ToString().Trim(), VariablesWeb.AuthKey);
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Tipoasignacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOASIGNACIONX);
                    cmd.Parameters.Add("Out_Cur_AsigInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJA.XAERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJA.XTIPOASIGNACION = Convert.ToInt32(dr["ID_TIPO_ASIGNACION"].ToString().Trim());
                        o_TGENM_BANDEJA.XINSPECCION = Convert.ToInt32(dr["ESTADO_INSPECCION"].ToString().Trim());
                        o_TGENM_BANDEJA.XDESCRIPINSPECCION = dr["DESCRIP_INSPECCION"].ToString().Trim();
                        o_TGENM_BANDEJA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJA.Add(o_TGENM_BANDEJA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA;
                }
            }
        }

        public List<T_GENM_BANDEJA> prd_sel_aero_emp_certificado(string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_aero_emp_certificado", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_AsigInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        /*Permite listar los registros de la bandeja en general*/
        public List<T_GENM_BANDEJA> prd_select_bandeja_general(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_general", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("Out_Cur_BandejaGeneral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJA.TotalVirtual = Convert.ToInt32(cmd.Parameters[8].Value.ToString().Trim());
                        l_GENM_BANDEJA.Add(o_TGENM_BANDEJA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJA;
                }
            }
        }

        public List<T_GENM_BANDEJA> prd_sel_per_juri_razon_social(string XPERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_per_juri_razon_social", cn))
                {
                    

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Per_Juri_Razon_Social", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA_BANDEJA = dr["ID_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        public List<T_GENM_BANDEJA> prd_select_bandeja_total_pa(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_bandeja_empresas", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_BandejaEmpresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XIDPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.CONTREGISTRO = Convert.ToInt32(dr["CONTREGISTRO"].ToString().Trim());
                        o_TGENM_BANDEJAEMPRESA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        public List<T_GENM_BANDEJA> prd_sel_aero_emp_padm(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Estado_Aeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_aero_emp_padm", cn))
                {
                    string TIPOAERONAVEX = filtro_Tipo_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOSERVICIOX = filtro_Tipo_Servicio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Tipo_Servicio.ToString().Trim(), VariablesWeb.AuthKey);
                    string ESTADOAERONAVEX = filtro_Estado_Aeronave.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(filtro_Estado_Aeronave.ToString().Trim(), VariablesWeb.AuthKey);
                    string RAZONSOCIAL = txtRazonSocial.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtRazonSocial.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(RAZONSOCIAL);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtMatricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtSerie.Trim().ToUpper();
                    cmd.Parameters.Add("In_Tipoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOAERONAVEX);
                    cmd.Parameters.Add("In_Tiposervicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOSERVICIOX);
                    cmd.Parameters.Add("In_Estadoaeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(ESTADOAERONAVEX);
                    cmd.Parameters.Add("Out_Cur_AsigInspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA> l_GENM_BANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA o_TGENM_BANDEJAEMPRESA = new T_GENM_BANDEJA();
                        o_TGENM_BANDEJAEMPRESA.XBANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.XIDPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_BANDEJAEMPRESA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XCATEGORIAAERONAVE = dr["CATEGORIA_AERONAVE"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XESTADO_AERONAVE = dr["ID_ESTADO_AERONAVE_PA"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.XDESRAP = dr["RAP"].ToString().Trim();
                        o_TGENM_BANDEJAEMPRESA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_BANDEJAEMPRESA.Add(o_TGENM_BANDEJAEMPRESA);
                    }

                    cn.Close();
                    return l_GENM_BANDEJAEMPRESA;
                }
            }
        }

        public BEReporteParqueAereo prd_select_prepara_reporte_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_prepara_reporte_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aeronave_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteParqueAereo T_Genm_Bandeja = new BEReporteParqueAereo();

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_AERONAVE_PA> l_T_Mae_Tipo_Aeronave_PA = new List<T_MAE_TIPO_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Aeronave_PA.Add(
                            new T_MAE_TIPO_AERONAVE_PA()
                            {
                                ID_TIPO_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_AERONAVE_PA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Genm_Bandeja.T_Genm_Persona_Juridica = l_T_Genm_persona_Juridica;
                    //T_Genm_Bandeja. = l_T_Mae_Tipo_Aeronave_PA;

                    cn.Close();
                    return T_Genm_Bandeja;
                }
            }
        }

        public T_GENM_BANDEJA prd_select_reporte_general_ds( string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_reporte_general_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Reporte_General", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_BANDEJA T_Genm_Bandeja = new T_GENM_BANDEJA();

                    List<T_GENM_BANDEJA> l_T_Genm_Bandeja = new List<T_GENM_BANDEJA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA obj = new T_GENM_BANDEJA();

                        obj.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj.XRAZONSOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        obj.XDESRAP = dr["RAP"].ToString().Trim();
                        obj.XCATEGORIAAERONAVE = dr["DES_CATEGORIA"].ToString().Trim();
                        obj.DES_TIPO_AERONAVE = dr["DES_TIPO_AERONAVE"].ToString().Trim();
                        obj.DES_TIPO_SERVICIO = dr["DES_TIPO_SERVICIO"].ToString().Trim();
                        obj.DES_REGISTRO_AERONAVE = dr["DES_ESTADO_REGISTRO_AERONAVE"].ToString().Trim();
                        obj.XFABRICANTE_PA = dr["DES_FABRICANTE"].ToString().Trim();
                        obj.XMODELO_PA = dr["DESC_MODELO"].ToString().Trim();


                        l_T_Genm_Bandeja.Add(obj);
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RUC = DataUtil.ObjectToStringTryParse(dr["RUC"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    T_Genm_Bandeja.l_T_Genm_Bandeja = l_T_Genm_Bandeja;
                    T_Genm_Bandeja.T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica;

                    cn.Close();
                    return T_Genm_Bandeja;
                }
            }
        }

        public BEReporteParqueAereo prd_sel_prepara_rpt_pa_admin()
        {
            using (OracleConnection cn = new OracleConnection(cadena)) 
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_sel_prepara_rpt_pa_admin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aeronave_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Servicio_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    BEReporteParqueAereo T_Genm_Parque_Aereo = new BEReporteParqueAereo();

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = 0,
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_AERONAVE_PA> l_T_Mae_Tipo_Aeronave_PA = new List<T_MAE_TIPO_AERONAVE_PA>();

                    l_T_Mae_Tipo_Aeronave_PA.Add(
                            new T_MAE_TIPO_AERONAVE_PA()
                            {
                                ID_TIPO_AERONAVE_PA = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Mae_Tipo_Aeronave_PA.Add(
                            new T_MAE_TIPO_AERONAVE_PA()
                            {
                                ID_TIPO_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_AERONAVE_PA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_TIPO_SERVICIO_PA> l_T_Mae_Tipo_Servicio_PA = new List<T_MAE_TIPO_SERVICIO_PA>();

                    l_T_Mae_Tipo_Servicio_PA.Add(
                            new T_MAE_TIPO_SERVICIO_PA()
                            {
                                ID_TIPO_SERVICIO_PA = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );
                    
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_T_Mae_Tipo_Servicio_PA.Add(
                            new T_MAE_TIPO_SERVICIO_PA()
                            {
                                ID_TIPO_SERVICIO_PA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_PA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_SITUACION_AERONAVE_PA> l_T_Mae_Estado_PA = new List<T_MAE_SITUACION_AERONAVE_PA>();

                    l_T_Mae_Estado_PA.Add(
                            new T_MAE_SITUACION_AERONAVE_PA()
                            {
                                ID_SITUACION_AERONAVE_PA = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_T_Mae_Estado_PA.Add(
                            new T_MAE_SITUACION_AERONAVE_PA()
                            {
                                ID_SITUACION_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_AERONAVE_PA"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        l_T_Mae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_ANO> l_T_Mae_Ano = new List<T_MAE_ANO>();
                                       
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        l_T_Mae_Ano.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Genm_Parque_Aereo.T_Genm_Persona_Juridica = l_T_Genm_persona_Juridica;
                    T_Genm_Parque_Aereo.T_Mae_Tipo_Aeronave_pa = l_T_Mae_Tipo_Aeronave_PA;
                    T_Genm_Parque_Aereo.T_Mae_Tipo_Servicio_pa = l_T_Mae_Tipo_Servicio_PA;
                    T_Genm_Parque_Aereo.T_Mae_Situacion_Aeronave_pa = l_T_Mae_Estado_PA;                    
                    T_Genm_Parque_Aereo.T_Mae_Mes = l_T_Mae_Mes;
                    T_Genm_Parque_Aereo.T_Mae_Ano = l_T_Mae_Ano;

                    cn.Close();
                    return T_Genm_Parque_Aereo;
                }
            }
        }


        public Dictionary<string, object> prd_Changue_estadoPA(string xid_aeronave_pa, string str_matricula, string xid_estado_aeronave, int id_new_estado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_changue_estado_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    
                    cmd.Parameters.Add("In_Id_aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_aeronave_pa, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_str_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_matricula.ToString().Trim();
                    cmd.Parameters.Add("In_Id_estado_aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(xid_estado_aeronave.ToString());
                    cmd.Parameters.Add("In_Id_new_estado_aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = id_new_estado;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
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

        public T_GENM_BANDEJA prd_get_datos_parte_mensual(string str_matricula, string str_serie)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_get_datos_parte_mensual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_matricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = str_serie.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cambio_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cambio_Propietario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_BANDEJA T_Genm_Bandeja = new T_GENM_BANDEJA();
                    
                    T_Genm_Bandeja.T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dr["NUMERO_SERIE"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XFABRICANTE_PA = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XMODELO_PA = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.ID_ESTADO_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_AERONAVE_PA"]);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XID_AERONAVE_PA_BANDEJA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Genm_Bandeja.T_Genm_Aeronave_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        
                    }

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Motor_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA();
                        o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        l_Motor_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }
                    T_Genm_Bandeja.l_T_Genm_Motor_PA = l_Motor_PA;

                    List<T_GENM_HELICES_PA> l_Helice_PA = new List<T_GENM_HELICES_PA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                        o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        l_Helice_PA.Add(o_Genm_Helices_PA);
                    }
                    T_Genm_Bandeja.l_T_Genm_Helice_PA = l_Helice_PA;

                    List<T_GENM_CAMBIO_MATRICULA_PA> l_Cambio_Matricula = new List<T_GENM_CAMBIO_MATRICULA_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA = new T_GENM_CAMBIO_MATRICULA_PA();
                        o_TGENM_CAMBIOMATRICULAPA.XCAMBIO_MATRICULA_PA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_MATRICULA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOMATRICULAPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOMATRICULAPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_CAMBIOMATRICULAPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        o_TGENM_CAMBIOMATRICULAPA.MATRICULA_ANTERIOR = dr["MATRICULA_ANTERIOR"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.MATRICULA_NUEVA = dr["MATRICULA_NUEVA"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XDESCTIPOCAMBIO = dr["DESTIPOCAMBIO"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XDESCTIPOCAMBIOMATRI = dr["DESTIPOCAMBIOMATRICULA"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.NRO_TITULO = dr["NRO_TITULO"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.TOMO = dr["TOMO"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_TGENM_CAMBIOMATRICULAPA.XFECHA_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_VIGENCIA"]);                        
                        l_Cambio_Matricula.Add(o_TGENM_CAMBIOMATRICULAPA);
                    }
                    T_Genm_Bandeja.l_T_Genm_Cambio_Matricula = l_Cambio_Matricula;

                    List<T_GENM_CAMBIO_PROPIETARIO_PA> l_Cambio_Propietario = new List<T_GENM_CAMBIO_PROPIETARIO_PA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                        o_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_PROPIETARIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICAANTERIOR = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_ANTERIOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICANUEVA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_NUEVA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TGENM_CAMBIOPROPIETARIOPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        o_TGENM_CAMBIOPROPIETARIOPA.XRAZON_ANTERIOR = dr["RAZON_ANTERIOR"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XRAZON_NUEVA = dr["RAZON_NUEVA"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XDESCTIPOCAMBIO = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO = dr["NRO_TITULO"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.TOMO = dr["TOMO"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XFECHA_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_VIGENCIA"]);
                        l_Cambio_Propietario.Add(o_TGENM_CAMBIOPROPIETARIOPA);
                    }
                    T_Genm_Bandeja.l_T_Genm_Cambio_Propietario = l_Cambio_Propietario;

                    cn.Close();
                    return T_Genm_Bandeja;
                }
            }
        }



    }
}
