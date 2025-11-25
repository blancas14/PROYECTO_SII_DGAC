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
    public class T_GEND_ACCIDENTES_AEREO_PA_DA : BaseConexion
    {
        public List<T_GEND_ACCIDENTES_AEREO_PA> Prd_SelPag_Accidentes_Aeronave(string xid_aeronave_pa, string contregistro, int NumPag = 0, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.Prd_SelPag_Accidentes_Aeronave", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_aeronave_pa.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(contregistro);
                    cmd.Parameters.Add("Out_Cur_Accidentes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACCIDENTES_AEREO_PA> l_GEND_ACCIDENTES_AEREO_PA = new List<T_GEND_ACCIDENTES_AEREO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACCIDENTES_AEREO_PA o_T_GEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_ACCIDENTE_AEREO_PA = CShrapEncryption.EncryptString(dr["ID_ACCIDENTE_AEREO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.CONTREGISTRO = Convert.ToInt32(dr["CONTREGISTRO"].ToString().Trim());
                        o_T_GEND_ACCIDENTES_AEREO_PA.CORRE = Convert.ToInt32(dr["CORRE"].ToString().Trim());
                        o_T_GEND_ACCIDENTES_AEREO_PA.TIP_ACCIDENTE = dr["TIP_ACCIDENTE"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.DESC_DANIO = dr["DESC_DANIO"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.FECHA = dr["FECHA"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.NOM_PAIS = dr["NOM_PAIS"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.LUGAR = dr["LUGAR"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_ACCIDENTES_AEREO_PA.Add(o_T_GEND_ACCIDENTES_AEREO_PA);
                    }

                    cn.Close();
                    return l_GEND_ACCIDENTES_AEREO_PA;
                }
            }
        }

        public T_GEND_ACCIDENTES_AEREO_PA prd_Cabecera_Accidente(string xbandeja, string xid_aeronave_pa, string contregistro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_Cabecera_Accidente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Bandeja", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xbandeja.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_aeronave_pa.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(contregistro);                                      
                    cmd.Parameters.Add("Out_Cur_Cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ACCIDENTES_AEREO_PA o_T_GEND_ACCIDENTES_AEREO_PA = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_BANDEJA = CShrapEncryption.EncryptString(dr["ID_BANDEJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.CONTREGISTRO = Convert.ToInt32(dr["CONTREGISTRO"].ToString().Trim());
                        o_T_GEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_ACCIDENTES_AEREO_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.MARCA_MODELO = dr["MARCA_MODELO"].ToString().Trim();
                        o_T_GEND_ACCIDENTES_AEREO_PA.DESC_SITUACION = dr["DESC_SITUACION"].ToString().Trim();
                    }
                    
                    cn.Close();
                    return o_T_GEND_ACCIDENTES_AEREO_PA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_AccidenteAereo(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_AccidenteAereo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CONTREGISTRO;
                    
                    //Informe
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(objAcidentesAereo.FEC_INFORME).Date;
                    cmd.Parameters.Add("In_Desc_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.DESC_INFORME;
                    cmd.Parameters.Add("In_Fec_InformeFinal", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(objAcidentesAereo.FEC_FINAL).Date;
                    cmd.Parameters.Add("In_Desc_InformeFinal", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.DESC_INFINAL==null ? "": objAcidentesAereo.DESC_INFINAL;
                    
                    //accidente
                    cmd.Parameters.Add("In_Id_TipoAccidente", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_TIPO_ACCIDENTE==null? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_TIPO_ACCIDENTE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Accidente", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(objAcidentesAereo.FEC_ACCIDENTE).Date;
                    cmd.Parameters.Add("In_Hora_Accidente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.HORA_ACCIDENTE;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XPAIS==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(objAcidentesAereo.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_LugarTramo", OracleDbType.Int32, ParameterDirection.Input).Value =objAcidentesAereo.XID_LUGAR_TRAMO==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_LUGAR_TRAMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NomPiloto", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.NOM_PILOTO==null ?"" :objAcidentesAereo.NOM_PILOTO;
                    cmd.Parameters.Add("In_NomCopiloto", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.NOM_COPILOTO ==null ? "" : objAcidentesAereo.NOM_COPILOTO;
                    cmd.Parameters.Add("In_Id_Inspector1", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR1==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR1, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector2", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR_2==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR_2, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Inspector_PA1", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR_PA_1 == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR_PA_1, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector_PA2", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR_PA_2 == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR_PA_2, VariablesWeb.AuthKey));


                    //Daños
                    cmd.Parameters.Add("In_Id_Danio", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.ID_TIPO_DANIO==null ? "" : objAcidentesAereo.ID_TIPO_DANIO.ToString().Trim();
                    cmd.Parameters.Add("In_MuertosTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.MUERTOS_TRIP;
                    cmd.Parameters.Add("In_MuertosTot", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.MUERTOS_TOT;
                    cmd.Parameters.Add("In_GravesTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.GRAVES_TRIP;
                    cmd.Parameters.Add("In_GravesTot", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.GRAVES_TOT;
                    cmd.Parameters.Add("In_LevesTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.LEVES_TRIP;
                    cmd.Parameters.Add("In_LevesTot", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.LEVES_TOT;
                    cmd.Parameters.Add("In_CantTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CANT_TRIP;
                    cmd.Parameters.Add("In_CantPsj", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CANT_PASJ;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objAcidentesAereo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objAcidentesAereo.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objAcidentesAereo.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[32].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[33].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GEND_ACCIDENTES_AEREO_PA prd_detalle_Accidente(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_Accidente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Accidente_Aronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objAcidentesAereo.XID_ACCIDENTE_AEREO_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objAcidentesAereo.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_ContRegistro", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CONTREGISTRO;
                    cmd.Parameters.Add("In_corre", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CORRE;
                    cmd.Parameters.Add("Out_Cur_Accidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ACCIDENTES_AEREO_PA obj_T_GEND_ACCIDENTES_AEREO_PA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GEND_ACCIDENTES_AEREO_PA = new T_GEND_ACCIDENTES_AEREO_PA();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_ACCIDENTE_AEREO_PA = CShrapEncryption.EncryptString(dr["ID_ACCIDENTE_AEREO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.CONTREGISTRO = Convert.ToInt32(dr["CONTREGISTRO"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.CORRE = Convert.ToInt32(dr["CORRE"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_TIPO_ACCIDENTE = CShrapEncryption.EncryptString(dr["TIP_ACCIDENTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.FEC_ACCIDENTE = Convert.ToDateTime(dr["FEC_ACCIDENTE"]);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.HORA_ACCIDENTE = dr["HORA_ACCIDENTE"].ToString().Trim();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.NOM_PILOTO = dr["NOM_PILOTO"].ToString().Trim();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.NOM_COPILOTO = dr["NOM_COPILOTO"].ToString();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_INSPECTOR1 = CShrapEncryption.EncryptString(dr["ID_INSPECTOR1"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_INSPECTOR_2 = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_2"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.FEC_INFORME = dr["FEC_INFORME"].ToString();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.DESC_INFORME = dr["DESC_INFORME"].ToString().Trim();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.FEC_FINAL = dr["FEC_FINAL"].ToString().Trim();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.DESC_INFINAL = dr["DESC_INFFINAL"].ToString().Trim();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.ID_TIPO_DANIO = dr["ID_DANIO"].ToString().Trim();
                        obj_T_GEND_ACCIDENTES_AEREO_PA.MUERTOS_TRIP = Convert.ToInt32(dr["MUERTOS_TRIP"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.MUERTOS_TOT = Convert.ToInt32(dr["MUERTOS_TOT"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.GRAVES_TRIP = Convert.ToInt32(dr["GRAVES_TRIP"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.GRAVES_TOT = Convert.ToInt32(dr["GRAVES_TOT"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.LEVES_TRIP = Convert.ToInt32(dr["LEVES_TRIP"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.LEVES_TOT = Convert.ToInt32(dr["LEVES_TOT"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.CANT_TRIP = Convert.ToInt32(dr["CANT_TRIP"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.CANT_PASJ = Convert.ToInt32(dr["CANT_PASJ"].ToString().Trim());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XLUGARTRAMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_TRAMO"].ToString().Trim(),VariablesWeb.AuthKey) ;
                        obj_T_GEND_ACCIDENTES_AEREO_PA.DESC_INFINAL = dr["DESC_INFFINAL"].ToString().Trim();

                        obj_T_GEND_ACCIDENTES_AEREO_PA.FLG_MIGRADO = Convert.ToInt16(dr["FLG_MIGRACION"].ToString());
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_INSPECTOR_PA_1 = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_PA_1"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_ACCIDENTES_AEREO_PA.XID_INSPECTOR_PA_2 = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_PA_2"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();


                    return obj_T_GEND_ACCIDENTES_AEREO_PA;

                }
            }
        }

        public Dictionary<string, object> prd_actualizar_AccidenteAereo(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_AccidenteAereo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Accidente_Aereo_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_ACCIDENTE_AEREO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CONTREGISTRO;

                    //Informe
                    cmd.Parameters.Add("In_Fec_Informe", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(objAcidentesAereo.FEC_INFORME).Date;
                    cmd.Parameters.Add("In_Desc_Informe", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.DESC_INFORME;
                    cmd.Parameters.Add("In_Fec_InformeFinal", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(objAcidentesAereo.FEC_FINAL).Date;
                    cmd.Parameters.Add("In_Desc_InformeFinal", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.DESC_INFINAL == null ? "" : objAcidentesAereo.DESC_INFINAL;

                    //accidente
                    cmd.Parameters.Add("In_Id_TipoAccidente", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_TIPO_ACCIDENTE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_TIPO_ACCIDENTE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Accidente", OracleDbType.Date, ParameterDirection.Input).Value = objAcidentesAereo.FEC_ACCIDENTE;
                    cmd.Parameters.Add("In_Hora_Accidente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.HORA_ACCIDENTE;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XPAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XPAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(objAcidentesAereo.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_LugarTramo", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_LUGAR_TRAMO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_LUGAR_TRAMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NomPiloto", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.NOM_PILOTO == null ? "" : objAcidentesAereo.NOM_PILOTO;
                    cmd.Parameters.Add("In_NomCopiloto", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.NOM_COPILOTO == null ? "" : objAcidentesAereo.NOM_COPILOTO;
                    cmd.Parameters.Add("In_Id_Inspector1", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR1 == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR1, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector2", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR_2 == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR_2, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Inspector_PA1", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR_PA_1 == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR_PA_1, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector_PA2", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.XID_INSPECTOR_PA_2 == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAcidentesAereo.XID_INSPECTOR_PA_2, VariablesWeb.AuthKey));

                    //Daños
                    cmd.Parameters.Add("In_Id_Danio", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAcidentesAereo.ID_TIPO_DANIO == null ? "" : objAcidentesAereo.ID_TIPO_DANIO.ToString().Trim();
                    cmd.Parameters.Add("In_MuertosTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.MUERTOS_TRIP;
                    cmd.Parameters.Add("In_MuertosTot", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.MUERTOS_TOT;
                    cmd.Parameters.Add("In_GravesTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.GRAVES_TRIP;
                    cmd.Parameters.Add("In_GravesTot", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.GRAVES_TOT;
                    cmd.Parameters.Add("In_LevesTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.LEVES_TRIP;
                    cmd.Parameters.Add("In_LevesTot", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.LEVES_TOT;
                    cmd.Parameters.Add("In_CantTrip", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CANT_TRIP;
                    cmd.Parameters.Add("In_CantPsj", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.CANT_PASJ;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objAcidentesAereo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objAcidentesAereo.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objAcidentesAereo.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objAcidentesAereo.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[33].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[34].Value.ToString().Trim());

                    return result;

                }
            }
        }



    }
}
