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
    public class T_GEND_AERONAVE_PA_BANDEJA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar el segundo paso en la bandeja*/
        public Dictionary<string, object> prd_inserta_bandeja_envio(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_bandeja_envio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdBandeja", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XID_BANDEJA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Usuarioenvio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ENVIO;
                    //cmd.Parameters.Add("In_Fec_Recepcionado", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_RECEPCIONADO;
                    //cmd.Parameters.Add("In_Usuarioorigen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ORIGEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERONAVEPABANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_PersonaJuridica", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    string str_persona = CShrapEncryption.EncryptString(cmd.Parameters[10].Value.ToString().Trim(),VariablesWeb.AuthKey);

                    result.Add("In_XID_PersonaJuridica", str_persona);

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_reg_aeronave_cambios_pa(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA, string XPERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_reg_aeronave_cambios_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_REG;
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

        public Dictionary<string, object> prd_recepciona_bandeja(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_recepciona_bandeja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idaeronavepabandeja", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XID_AERONAVE_PA_BANDEJA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Recepcionado", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_RECEPCIONADO;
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
        /*Permite devolver el registro de la aeronave*/
        public Dictionary<string, object> prd_inserta_bandeja_devolucion(T_GEND_AERONAVE_PA_BANDEJA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_bandeja_devolucion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERONAVEPABANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_ACT;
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

        public T_GEND_AERONAVE_PA_BANDEJA prd_EstadisticoHorasVueloXAeronave(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_HorasVueloXAeronave", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Matricula.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Id_TipoAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_TipoAeronave.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matriculas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_PERSONA_JURIDICA> l_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Persona_Juridica.Add(
                                                    new T_GENM_PERSONA_JURIDICA()
                                                    {
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"])
                                                    }
                                                );
                    }


                    List<T_GENM_AERONAVE_PA> l_Genm_Aeronave_Matricula = new List<T_GENM_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Aeronave_Matricula.Add(
                                                    new T_GENM_AERONAVE_PA()
                                                    {
                                                        ID_BANDEJA = DataUtil.ObjectToIntTryParse(dr["ID_BANDEJA"]),
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        XRAZONSOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]),
                                                        XMODELO_PA = DataUtil.ObjectToString(dr["MARCA_MODELO"])
                                                    }
                                                );
                    }

                    List<T_GENM_PARTE_AERONAVE_PA> l_Genm_Parte_Aeronave_PA = new List<T_GENM_PARTE_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Genm_Parte_Aeronave_PA.Add(
                            new T_GENM_PARTE_AERONAVE_PA()
                            {
                                CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]),
                                HORA_MES_HORA = DataUtil.ObjectToIntTryParse(dr["HORA"]),
                                HORA_MES_MINUTO = DataUtil.ObjectToIntTryParse(dr["MINUTO"]),
                                XMES = DataUtil.ObjectToIntTryParse(dr["MES_INFO"]),
                                XANO = DataUtil.ObjectToString(dr["ANIO_INFO"]),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Persona_Juridica = l_Genm_Persona_Juridica;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Aeronave_Matricula = l_Genm_Aeronave_Matricula;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Aeronave_PA = l_Genm_Parte_Aeronave_PA;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;

                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

        public T_GEND_AERONAVE_PA_BANDEJA prd_EstadisticoHorasVueloXMotor(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_HorasVueloXMotor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear(); 
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Matricula.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Id_TipoAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_TipoAeronave.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Datos_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Motor.Add(
                                                    new T_GENM_MOTOR_AERONAVE_PA()
                                                    {
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"]),
                                                        XMODELO_PA = DataUtil.ObjectToString(dr["MARCA_MODELO"])
                                                    }
                                                );
                    }


                    List<T_GENM_PARTE_MOTOR_PA> l_Genm_Parte_Motor_PA = new List<T_GENM_PARTE_MOTOR_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Parte_Motor_PA.Add(
                            new T_GENM_PARTE_MOTOR_PA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"]),
                                HORA_MES_HORA = DataUtil.ObjectToIntTryParse(dr["HORA"]),
                                HORA_MES_MINUTO = DataUtil.ObjectToIntTryParse(dr["MINUTO"]),
                                MES = DataUtil.ObjectToIntTryParse(dr["MES_INFO"]),
                                ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO_INFO"]),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Motor_Aeronave_Pa = l_Genm_Motor;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Motor_PA = l_Genm_Parte_Motor_PA;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;

                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

        public T_GEND_AERONAVE_PA_BANDEJA prd_EstadisticoHorasVueloXHelice(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_HorasVueloXHelice", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Matricula.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Id_TipoAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_TipoAeronave.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Datos_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_HELICES_PA> l_Genm_Helice = new List<T_GENM_HELICES_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Helice.Add(
                                                    new T_GENM_HELICES_PA()
                                                    {
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"]),
                                                        XMODELO_PA = DataUtil.ObjectToString(dr["MARCA_MODELO"]),
                                                        DESCRIPCION_FABRICANTE = DataUtil.ObjectToString(dr["DESCRIPCION_FABRICANTE"]),
                                                        DESCRIPCION_MODELO = DataUtil.ObjectToString(dr["DESCRIPCION_MODELO"]),
                                                    }
                                                );
                    }


                    List<T_GENM_PARTE_HELICES_PA> l_Genm_Parte_Helice = new List<T_GENM_PARTE_HELICES_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Parte_Helice.Add(
                            new T_GENM_PARTE_HELICES_PA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"]),
                                HORA_MES_HORA = DataUtil.ObjectToIntTryParse(dr["HORA"]),
                                HORA_MES_MINUTO = DataUtil.ObjectToIntTryParse(dr["MINUTO"]),
                                MES = DataUtil.ObjectToIntTryParse(dr["MES_INFO"]),
                                ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO_INFO"]),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Helice = l_Genm_Helice;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Helice_PA = l_Genm_Parte_Helice;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;

                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

        public T_GEND_AERONAVE_PA_BANDEJA rpt_ParteMensualMotor(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_ParteMensualMotor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Matricula.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Mes);
                    cmd.Parameters.Add("In_Id_TipoAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_TipoAeronave.ToString().Trim();
                    //cmd.Parameters.Add("Out_Cur_Motores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_ParteMensual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();


                    /*
                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_Pa = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Motor_Aeronave_Pa.Add(
                                                    new T_GENM_MOTOR_AERONAVE_PA()
                                                    {
                                                        ROWN = DataUtil.ObjectToIntTryParse(dr["ROWN"]),
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]),
                                                        CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]),
                                                        ID_MOTOR_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_MOTOR_AERONAVE_PA"]),
                                                        XITEM = DataUtil.ObjectToString(dr["ITEM"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        DESCRIPCION_FABRICANTE = DataUtil.ObjectToString(dr["DESCRIPCION_FABRICANTE"]),
                                                        DESCRIPCION_MODELO = DataUtil.ObjectToString(dr["DESCRIPCION_MODELO"]),
                                                        DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION_POSICION"])
                                                    }
                                                );
                    }

                    */


                    List<T_GENM_PARTE_MOTOR_PA> l_Genm_Parte_Motor_PA = new List<T_GENM_PARTE_MOTOR_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Parte_Motor_PA.Add(
                                                    new T_GENM_PARTE_MOTOR_PA()
                                                    {
                                                        ROWN = DataUtil.ObjectToIntTryParse(dr["ROWN"]),
                                                        //ID_PARTE_MOTOR_PA = DataUtil.ObjectToIntTryParse(dr["ID_PARTE_MOTOR_PA"]),
                                                        MES = DataUtil.ObjectToIntTryParse(dr["MES"]),
                                                        ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO"]),
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        //ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]),
                                                        //CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]),
                                                        //ID_MOTOR_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_MOTOR_AERONAVE_PA"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        XITEM = DataUtil.ObjectToString(dr["ITEM"]),
                                                        //ID_TIPO_SITUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SITUACION"]),
                                                        DESCRIPCION_FABRICANTE = DataUtil.ObjectToString(dr["DESCRIPCION_FABRICANTE"]),
                                                        DESCRIPCION_MODELO = DataUtil.ObjectToString(dr["DESCRIPCION_MODELO"]),
                                                        //DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION_POSICION"]),
                                                        HTOTAL_GENERAL_ANT = DataUtil.ObjectToString(dr["HTOTAL_GENERAL_ANT"]),
                                                        HTOTAL_MES = DataUtil.ObjectToString(dr["HTOTAL_MES"]),
                                                        HTOTAL_ACUMULADO = DataUtil.ObjectToString(dr["HTOTAL_ACUMULADO"]),
                                                        HLIMITE_OVERHAUL = DataUtil.ObjectToString(dr["HLIMITE_OVERHAUL"]),
                                                        HULTIMO_LIMITE_OVERHAUL = DataUtil.ObjectToString(dr["HULTIMO_LIMITE_OVERHAUL"]),
                                                        HDISP_OPERACION = DataUtil.ObjectToString(dr["HDISP_OPERACION"]),
                                                        HORA_OBSERVACION = DataUtil.ObjectToString(dr["HORA_OBSERVACION"]),
                                                        CICLO_TOTAL_ANTERIOR = DataUtil.ObjectToIntTryParse(dr["CICLO_TOTAL_ANTERIOR"]),
                                                        CICLO_HORA_MES = DataUtil.ObjectToIntTryParse(dr["CICLO_HORA_MES"]),
                                                        CICLO_TOTAL_ACUMULADO = DataUtil.ObjectToIntTryParse(dr["CICLO_TOTAL_ACUMULADO"]),
                                                        CICLO_LIMITE_OH = DataUtil.ObjectToIntTryParse(dr["CICLO_LIMITE_OH"]),
                                                        CICLO_ULTIMO_OH = DataUtil.ObjectToIntTryParse(dr["CICLO_ULTIMO_OH"]),
                                                        CICLO_OPERACION = DataUtil.ObjectToIntTryParse(dr["CICLO_OPERACION"]),
                                                        CICLO_OBSERVACION = DataUtil.ObjectToString(dr["CICLO_OBSERVACION"]),
                                                        XTIPO_SITUACION = DataUtil.ObjectToString(dr["DESSITUACION"]),
                                                        XHORA_FECHA_TURM = DataUtil.ObjectToString(dr["XHORA_FECHA_TURM"]),
                                                        ABREV_PROPULSION = DataUtil.ObjectToString(dr["DESC_ABREVIACION_PROPULSION"])
                                                    }
                                                );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }


                    //T_Gend_Aeronave_PA_Bandeja.l_Genm_Motor_Aeronave_Pa = l_Genm_Motor_Aeronave_Pa;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Motor_PA = l_Genm_Parte_Motor_PA;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;
                    

                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }


        public T_GEND_AERONAVE_PA_BANDEJA rpt_ParteMensualHelice(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_ParteMensualHelice", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Matricula.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Mes);
                    cmd.Parameters.Add("In_Id_TipoAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_TipoAeronave.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_ParteMensual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_PARTE_MOTOR_PA> l_Genm_Parte_Motor_PA = new List<T_GENM_PARTE_MOTOR_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Parte_Motor_PA.Add(
                                                    new T_GENM_PARTE_MOTOR_PA()
                                                    {
                                                        ROWN = DataUtil.ObjectToIntTryParse(dr["ROWN"]),
                                                        MES = DataUtil.ObjectToIntTryParse(dr["MES"]),
                                                        ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO"]),
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        XITEM = DataUtil.ObjectToString(dr["ITEM"]),
                                                        DESCRIPCION_FABRICANTE = DataUtil.ObjectToString(dr["DESCRIPCION_FABRICANTE"]),
                                                        DESCRIPCION_MODELO = DataUtil.ObjectToString(dr["DESCRIPCION_MODELO"]),
                                                        HTOTAL_GENERAL_ANT = DataUtil.ObjectToString(dr["HTOTAL_GENERAL_ANT"]),
                                                        HTOTAL_MES = DataUtil.ObjectToString(dr["HTOTAL_MES"]),
                                                        HTOTAL_ACUMULADO = DataUtil.ObjectToString(dr["HTOTAL_ACUMULADO"]),
                                                        HLIMITE_OVERHAUL = DataUtil.ObjectToString(dr["HLIMITE_OVERHAUL"]),
                                                        HULTIMO_LIMITE_OVERHAUL = DataUtil.ObjectToString(dr["HULTIMO_LIMITE_OVERHAUL"]),
                                                        HDISP_OPERACION = DataUtil.ObjectToString(dr["HDISP_OPERACION"]),
                                                        HORA_OBSERVACION = DataUtil.ObjectToString(dr["HORA_OBSERVACION"]),
                                                        //CICLO_TOTAL_ANTERIOR = DataUtil.ObjectToIntTryParse(dr["CICLO_TOTAL_ANTERIOR"]),
                                                        //CICLO_HORA_MES = DataUtil.ObjectToIntTryParse(dr["CICLO_HORA_MES"]),
                                                        //CICLO_TOTAL_ACUMULADO = DataUtil.ObjectToIntTryParse(dr["CICLO_TOTAL_ACUMULADO"]),
                                                        //CICLO_LIMITE_OH = DataUtil.ObjectToIntTryParse(dr["CICLO_LIMITE_OH"]),
                                                        //CICLO_ULTIMO_OH = DataUtil.ObjectToIntTryParse(dr["CICLO_ULTIMO_OH"]),
                                                        //CICLO_OPERACION = DataUtil.ObjectToIntTryParse(dr["CICLO_OPERACION"]),
                                                        //CICLO_OBSERVACION = DataUtil.ObjectToString(dr["CICLO_OBSERVACION"]),
                                                        XTIPO_SITUACION = DataUtil.ObjectToString(dr["DESSITUACION"]),
                                                        XHORA_FECHA_TURM = DataUtil.ObjectToString(dr["XHORA_FECHA_TURM"])
                                                    }
                                                );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Motor_PA = l_Genm_Parte_Motor_PA;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;


                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

        public T_GEND_AERONAVE_PA_BANDEJA rpt_ParteMensualAeronave(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_ParteMensualAeronave", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Str_Matricula.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("In_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Mes);
                    cmd.Parameters.Add("In_Id_TipoAeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_TipoAeronave.ToString().Trim();
                    cmd.Parameters.Add("Out_Cur_Aeronaves", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_ParteMensual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_AERONAVE_PA> l_Genm_Aeronave_Matricula = new List<T_GENM_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Aeronave_Matricula.Add(
                                                    new T_GENM_AERONAVE_PA()
                                                    {
                                                        ROWN = DataUtil.ObjectToIntTryParse(dr["ROWN"]),
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]),
                                                        ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        XMODELO_PA = DataUtil.ObjectToString(dr["MODELO"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                                                    }
                                                );
                    }


                    List<T_GENM_PARTE_MOTOR_PA> l_Genm_Parte_Motor_PA = new List<T_GENM_PARTE_MOTOR_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Parte_Motor_PA.Add(
                                                    new T_GENM_PARTE_MOTOR_PA()
                                                    {
                                                        //ID_PARTE_MOTOR_PA = DataUtil.ObjectToIntTryParse(dr["ID_PARTE_MOTOR_PA"]),
                                                        MES = DataUtil.ObjectToIntTryParse(dr["MES"]),
                                                        ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO"]),
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_AERONAVE_PA"]),
                                                        CONTREGISTRO = DataUtil.ObjectToIntTryParse(dr["CONTREGISTRO"]),
                                                       //ID_MOTOR_AERONAVE_PA = DataUtil.ObjectToIntTryParse(dr["ID_MOTOR_AERONAVE_PA"]),
                                                       //XITEM = DataUtil.ObjectToString(dr["ITEM"]),
                                                        ID_TIPO_SITUACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SITUACION"]),
                                                        HTOTAL_GENERAL_ANT = DataUtil.ObjectToString(dr["HTOTAL_GENERAL_ANT"]),
                                                        HTOTAL_MES = DataUtil.ObjectToString(dr["HTOTAL_MES"]),
                                                        HTOTAL_ACUMULADO = DataUtil.ObjectToString(dr["HTOTAL_ACUMULADO"]),
                                                        HLIMITE_OVERHAUL = DataUtil.ObjectToString(dr["HLIMITE_OVERHAUL"]),
                                                        HULTIMO_LIMITE_OVERHAUL = DataUtil.ObjectToString(dr["HULTIMO_LIMITE_OVERHAUL"]),
                                                        HDISP_OPERACION = DataUtil.ObjectToString(dr["HDISP_OPERACION"]),
                                                        HORA_OBSERVACION = DataUtil.ObjectToString(dr["HORA_OBSERVACION"]),
                                                        CICLO_TOTAL_ANTERIOR = DataUtil.ObjectToIntTryParse(dr["CICLO_TOTAL_ANTERIOR"]),
                                                        CICLO_HORA_MES = DataUtil.ObjectToIntTryParse(dr["CICLO_HORA_MES"]),
                                                        CICLO_TOTAL_ACUMULADO = DataUtil.ObjectToIntTryParse(dr["CICLO_TOTAL_ACUMULADO"]),
                                                        CICLO_LIMITE_OH = DataUtil.ObjectToIntTryParse(dr["CICLO_LIMITE_OH"]),
                                                        CICLO_ULTIMO_OH = DataUtil.ObjectToIntTryParse(dr["CICLO_ULTIMO_OH"]),
                                                        CICLO_OPERACION = DataUtil.ObjectToIntTryParse(dr["CICLO_OPERACION"]),
                                                        CICLO_OBSERVACION = DataUtil.ObjectToString(dr["CICLO_OBSERVACION"]),
                                                        //XTIPO_SITUACION = DataUtil.ObjectToString(dr["DESSITUACION"]),
                                                        XHORA_FECHA_TURM = DataUtil.ObjectToString(dr["XHORA_FECHA_TURM"])
                                                    }
                                                );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }


                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Aeronave_Matricula = l_Genm_Aeronave_Matricula;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Motor_PA = l_Genm_Parte_Motor_PA;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;


                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

        public T_GEND_AERONAVE_PA_BANDEJA prd_rpt_parte_horas_motor(string Id_Persona_Juridica, string Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_rpt_parte_horas_motor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("Out_Cur_Datos_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Motor.Add(
                                                    new T_GENM_MOTOR_AERONAVE_PA()
                                                    {
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                                                    }
                                                );
                    }


                    List<T_GENM_PARTE_MOTOR_PA> l_Genm_Parte_Motor_PA = new List<T_GENM_PARTE_MOTOR_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Parte_Motor_PA.Add(
                            new T_GENM_PARTE_MOTOR_PA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"]),
                                HORA_MES_HORA = DataUtil.ObjectToIntTryParse(dr["HORA"]),
                                HORA_MES_MINUTO = DataUtil.ObjectToIntTryParse(dr["MINUTO"]),
                                MES = DataUtil.ObjectToIntTryParse(dr["MES_INFO"]),
                                ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO_INFO"]),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Motor_Aeronave_Pa = l_Genm_Motor;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Motor_PA = l_Genm_Parte_Motor_PA;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;

                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

        public T_GEND_AERONAVE_PA_BANDEJA prd_rpt_parte_horas_helice(string Id_Persona_Juridica, string Id_Anio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.prd_rpt_parte_horas_helice", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Anio);
                    cmd.Parameters.Add("Out_Cur_Datos_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Parte_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_AERONAVE_PA_BANDEJA T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();

                    List<T_GENM_HELICES_PA> l_Genm_Helice = new List<T_GENM_HELICES_PA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Genm_Helice.Add(
                                                    new T_GENM_HELICES_PA()
                                                    {
                                                        ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                                        ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                                        NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                                        RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                                        MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                                        DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                                                    }
                                                );
                    }


                    List<T_GENM_PARTE_HELICES_PA> l_Genm_Parte_Helice = new List<T_GENM_PARTE_HELICES_PA>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Genm_Parte_Helice.Add(
                            new T_GENM_PARTE_HELICES_PA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),
                                RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]),
                                MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]),
                                ITEM = DataUtil.ObjectToIntTryParse(dr["ITEM"]),
                                NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]),
                                DESCRIPCION_POSICION = DataUtil.ObjectToString(dr["DESCRIPCION"]),
                                HORA_MES_HORA = DataUtil.ObjectToIntTryParse(dr["HORA"]),
                                HORA_MES_MINUTO = DataUtil.ObjectToIntTryParse(dr["MINUTO"]),
                                MES = DataUtil.ObjectToIntTryParse(dr["MES_INFO"]),
                                ANIO = DataUtil.ObjectToIntTryParse(dr["ANIO_INFO"]),
                            }
                        );
                    }

                    List<T_MAE_ANO> l_TMae_Anio = new List<T_MAE_ANO>();

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_TMae_Anio.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    List<T_MAE_MES> l_TMae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_TMae_Mes.Add(
                            new T_MAE_MES()
                            {
                                ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]),
                                DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"])
                            }
                        );
                    }

                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Helice = l_Genm_Helice;
                    T_Gend_Aeronave_PA_Bandeja.l_Genm_Parte_Helice_PA = l_Genm_Parte_Helice;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Anio = l_TMae_Anio;
                    T_Gend_Aeronave_PA_Bandeja.l_TMae_Mes = l_TMae_Mes;

                    cn.Close();
                    return T_Gend_Aeronave_PA_Bandeja;

                }
            }
        }

    }
}
