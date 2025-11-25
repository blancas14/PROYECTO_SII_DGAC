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
    public class T_GENM_SEGUROS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_SEGUROS> prd_sel_seguros(string In_Matricula = "", string In_Razonsocial= "", string In_tipo_poliza = "", string fec_fin = "", int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_aeronave_seguros", cn))
                {
                    In_Matricula = In_Matricula.Equals(string.Empty) == true ? "0" : In_Matricula;
                    In_Razonsocial = In_Razonsocial.Equals(string.Empty) == true ? "0" : In_Razonsocial;
                    fec_fin = fec_fin.Equals(string.Empty) == true ? "0" : fec_fin.ToString().Trim();


                    if (In_tipo_poliza == null || In_tipo_poliza.Trim() == "")
                    {
                        In_tipo_poliza = "0";
                    }
                    else
                    {
                        In_tipo_poliza = CShrapEncryption.DecryptString(In_tipo_poliza, VariablesWeb.AuthKey);
                    }


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Razonsocial", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Razonsocial.ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Matricula.ToUpper();
                    cmd.Parameters.Add("In_Tipo_Poliza", OracleDbType.Int32, ParameterDirection.Input).Value = In_tipo_poliza;
                    cmd.Parameters.Add("Out_Cur_BandejaEmpresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fec_Vigencia_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = fec_fin;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SEGUROS> l_GENM_SEGUROS = new List<T_GENM_SEGUROS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SEGUROS o_TGENM_SEGUROS = new T_GENM_SEGUROS();
                        string prueba = dr["ID_SEGUROS"].ToString().Trim();
                        
                        o_TGENM_SEGUROS.XSEGUROS = (dr["ID_SEGUROS"].ToString().Trim()).Equals(string.Empty) == true ? (dr["ID_SEGUROS"].ToString().Trim()) : CShrapEncryption.EncryptString(dr["ID_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_SEGUROS.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_SEGUROS.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_SEGUROS.XCONTREGISTRO = dr["CONTREGISTRO"].ToString().Trim(); 
                        o_TGENM_SEGUROS.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();                        
                        o_TGENM_SEGUROS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_SEGUROS.DESCRIPCION_COMPAÑIA = dr["DESCRIPCION_COMPAÑIA"].ToString().Trim();
                        o_TGENM_SEGUROS.TIPO_VENCIMIENTO_POLIZA = dr["TIPO_VENCIMIENTO_POLIZA"].ToString().Trim();
                        o_TGENM_SEGUROS.XFECHA_FIN_VIGENICIA = dr["FECHA_FIN_VIGENCIA"].ToString();
                        o_TGENM_SEGUROS.XFECHA_INICIO = dr["FECHA_INICIO_VIGENCIA"].ToString();
                        o_TGENM_SEGUROS.LIMITE_GEOGRAFICO = dr["LIMITE_GEOGRAFICO"].ToString();
                        o_TGENM_SEGUROS.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_SEGUROS.Add(o_TGENM_SEGUROS);
                    }

                    cn.Close();
                    return l_GENM_SEGUROS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_seguros(T_GENM_SEGUROS oSeguros)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_seguros", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Seguros", OracleDbType.Varchar2, ParameterDirection.Input).Value = oSeguros.XSEGUROS.ToString().Trim().Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(oSeguros.XSEGUROS, VariablesWeb.AuthKey); ;  
                    cmd.Parameters.Add("In_Id_Compañia_Seguros", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oSeguros.XCOMPANIA_SEGUROS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = oSeguros.FECHA_INICIO_VIGENCIA;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = oSeguros.FECHA_FIN_VIGENICIA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Char, ParameterDirection.Input).Value = oSeguros.MATRICULA;
                    cmd.Parameters.Add("In_ContRegistro", OracleDbType.Char, ParameterDirection.Input).Value = oSeguros.CONTREGISTRO;
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oSeguros.XAERONAVE_PA, VariablesWeb.AuthKey);                     
                    cmd.Parameters.Add("In_Limite_Geografico", OracleDbType.Char, ParameterDirection.Input).Value = oSeguros.LIMITE_GEOGRAFICO;
                    cmd.Parameters.Add("In_Id_Tipo_Vencimiento", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oSeguros.XTIPO_VENCIMIENTO_POLIZA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Char, ParameterDirection.Input).Value = oSeguros.OBSERVACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oSeguros.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oSeguros.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oSeguros.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oSeguros.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oSeguros.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oSeguros.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Seguros", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[17].Value.ToString().Trim());
                    result.Add("Id_Seguros", CShrapEncryption.EncryptString(cmd.Parameters[18].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    cn.Close();
                    return result;
                }
            }
        }

        public T_GENM_SEGUROS prd_detalle_seguros(T_GENM_SEGUROS o_Genm_Seguros)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_Seguros", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Seguros", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Seguros.XSEGUROS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Seguros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                   // List<T_GENM_SEGUROS> l_GENM_SEGUROS = new List<T_GENM_SEGUROS>();
                    T_GENM_SEGUROS o_GENM_SEGUROS = new T_GENM_SEGUROS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        
                        o_GENM_SEGUROS.XSEGUROS = CShrapEncryption.EncryptString(dr["ID_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SEGUROS.XCOMPANIA_SEGUROS = CShrapEncryption.EncryptString(dr["ID_COMPANIA_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SEGUROS.FECHA_INICIO_VIGENCIA = DateTime.Parse(dr["FECHA_INICIO_VIGENCIA"].ToString().Trim());
                        o_GENM_SEGUROS.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO_VIGENCIA"]);
                        o_GENM_SEGUROS.FECHA_FIN_VIGENICIA = DateTime.Parse(dr["FECHA_FIN_VIGENICIA"].ToString().Trim());
                        o_GENM_SEGUROS.XFECHA_FIN = DataUtil.DateToStrDMY(dr["FECHA_FIN_VIGENICIA"]);
                        o_GENM_SEGUROS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_SEGUROS.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SEGUROS.CONTREGISTRO = Convert.ToInt16(dr["CONTREGISTRO"].ToString().Trim());
                        o_GENM_SEGUROS.LIMITE_GEOGRAFICO = dr["LIMITE_GEOGRAFICO"].ToString().Trim();
                        o_GENM_SEGUROS.XTIPO_VENCIMIENTO_POLIZA = CShrapEncryption.EncryptString(dr["ID_TIPO_VENCIMIENTO_POLIZA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SEGUROS.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GENM_SEGUROS.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        //l_GENM_SEGUROS.Add(o_GENM_SEGUROS);
                    }

                    cn.Close();
                    return o_GENM_SEGUROS;
                }
            }
        }

    }
}
