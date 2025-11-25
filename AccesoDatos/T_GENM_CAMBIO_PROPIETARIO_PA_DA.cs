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
    public class T_GENM_CAMBIO_PROPIETARIO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los cambios de propietario*/
        public List<T_GENM_CAMBIO_PROPIETARIO_PA> prd_sel_pag_cambio_propietario(string txtContRegistro, string txtProPropietarioAnt, string txtProPropietarioAct, string txtProMotivo, string txtFechaDesde, string txtFechaHasta, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_cambio_propietario", cn))
                {
                    //string TIPOCAMBIO = txtProMotivo.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtProMotivo.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOCAMBIO = txtProMotivo.Equals(string.Empty) == true ? "0" : txtProMotivo.ToString().Trim();
                    string FECHADESDE = txtFechaDesde.Equals(string.Empty) == true ? "0" : txtFechaDesde.ToString().Trim();
                    string FECHAHASTA = txtFechaHasta.Equals(string.Empty) == true ? "0" : txtFechaHasta.ToString().Trim();
                    string PROPIETARIOANT = txtProPropietarioAnt.Equals(string.Empty) == true ? "0" : txtProPropietarioAnt.ToString().Trim().ToUpper();
                    string PROPIETARIOACT = txtProPropietarioAct.Equals(string.Empty) == true ? "0" : txtProPropietarioAct.ToString().Trim().ToUpper();
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtContRegistro.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Razon_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROPIETARIOANT;
                    cmd.Parameters.Add("In_Razon_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROPIETARIOACT;
                    cmd.Parameters.Add("In_Tipo_Cambio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOCAMBIO);
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = (FECHADESDE);
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = (FECHAHASTA);                    
                    cmd.Parameters.Add("Out_Cur_Cambio_Propietario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAMBIO_PROPIETARIO_PA> l_GENM_CAMBIOPROPIETARIOPA = new List<T_GENM_CAMBIO_PROPIETARIO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                        o_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_PROPIETARIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICAANTERIOR = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_ANTERIOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICANUEVA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_NUEVA"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_TGENM_CAMBIOPROPIETARIOPA.XTIPOCAMBIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CAMBIOPROPIETARIOPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        o_TGENM_CAMBIOPROPIETARIOPA.XRAZON_ANTERIOR = dr["RAZON_ANTERIOR"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XRAZON_NUEVA = dr["RAZON_NUEVA"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XDESCTIPOCAMBIO = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO = dr["NRO_TITULO"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.TOMO = dr["TOMO"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_TGENM_CAMBIOPROPIETARIOPA.XFECHA_VIGENCIA = DataUtil.DateToStrDMY(dr["FECHA_VIGENCIA"]);
                        o_TGENM_CAMBIOPROPIETARIOPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        l_GENM_CAMBIOPROPIETARIOPA.Add(o_TGENM_CAMBIOPROPIETARIOPA);
                    }


                    cn.Close();
                    return l_GENM_CAMBIOPROPIETARIOPA;
                }
            }
        }

        /*Permite insertar los cambios de propietario*/
        public Dictionary<string, object> prd_inserta_cambio_propietario(T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_cambio_propietario", cn))
                {

                    string DICTAMEN = o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN.ToUpper().ToString().Trim();
                    string TOMO = o_TGENM_CAMBIOPROPIETARIOPA.TOMO == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.TOMO.ToUpper().ToString().Trim();
                    string ASIENTO = o_TGENM_CAMBIOPROPIETARIOPA.ASIENTO == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.ASIENTO.ToUpper().ToString().Trim();
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XCONTREGISTRO, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica_Ant", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICAANTERIOR, VariablesWeb.AuthKey));                                        
                    //cmd.Parameters.Add("In_Dictamen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN.ToUpper();
                    cmd.Parameters.Add("In_Dictamen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DICTAMEN;
                    cmd.Parameters.Add("In_Id_Persona_Juridica_Nueva", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICANUEVA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nrotitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_CAMBIOPROPIETARIOPA.FECHA_EXPEDICION).Date;
                    cmd.Parameters.Add("In_Tomo", OracleDbType.Varchar2, ParameterDirection.Input).Value = TOMO;
                    //cmd.Parameters.Add("In_Fecha_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.FECHA_VIGENCIA;
                    cmd.Parameters.Add("In_Fecha_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_CAMBIOPROPIETARIOPA.XFECHA_VIGENCIA).Date;
                    cmd.Parameters.Add("In_Asiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = ASIENTO;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.OBSERVACION == null ?"" : o_TGENM_CAMBIOPROPIETARIOPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Cambio_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_CAMBIOPROPIETARIOPA.ID_TIPO_CAMBIO_PA);

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CAMBIOPROPIETARIOPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                                  


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[17].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[18].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[19].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite insertar los cambios de propietario*/
        public Dictionary<string, object> prd_actua_camb_propietario_pa(T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actua_camb_propietario_pa", cn))
                {

                    string DICTAMEN = o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN.ToUpper().ToString().Trim();
                    string TOMO = o_TGENM_CAMBIOPROPIETARIOPA.TOMO == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.TOMO.ToUpper().ToString().Trim();
                    string ASIENTO = o_TGENM_CAMBIOPROPIETARIOPA.ASIENTO == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.ASIENTO.ToUpper().ToString().Trim();

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cambio_Propietario_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Dictamen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DICTAMEN;
                    cmd.Parameters.Add("In_Nrotitulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_CAMBIOPROPIETARIOPA.FECHA_EXPEDICION).Date;
                    cmd.Parameters.Add("In_Tomo", OracleDbType.Varchar2, ParameterDirection.Input).Value = TOMO;
                    cmd.Parameters.Add("In_Fecha_Vigencia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_TGENM_CAMBIOPROPIETARIOPA.XFECHA_VIGENCIA).Date;
                    cmd.Parameters.Add("In_Asiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = ASIENTO;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.OBSERVACION == null ? "" : o_TGENM_CAMBIOPROPIETARIOPA.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Cambio_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_CAMBIOPROPIETARIOPA.ID_TIPO_CAMBIO_PA);

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CAMBIOPROPIETARIOPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOPROPIETARIOPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XAERONAVEPA, VariablesWeb.AuthKey)));

                    return result;

                }
            }
        }

        /*Permite listar los cambios de propietario por el identificador propio del cambio de propietario*/
        public T_GENM_CAMBIO_PROPIETARIO_PA prd_detalle_cambio_propietario(T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_cambio_propietario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cambio_Propietario_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Cambio_Propietario_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CAMBIO_PROPIETARIO_PA obj_TGENM_CAMBIOPROPIETARIOPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                        obj_TGENM_CAMBIOPROPIETARIOPA.ID_CAMBIO_PROPIETARIO_PA = 0;
                        obj_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_PROPIETARIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOPROPIETARIOPA.XAERONAVEPA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOPROPIETARIOPA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        //obj_TGENM_CAMBIOPROPIETARIOPA.XTIPOCAMBIOPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOPROPIETARIOPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        obj_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICAANTERIOR = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_ANTERIOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICANUEVA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA_NUEVA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_CAMBIOPROPIETARIOPA.XRAZON_ANTERIOR = dr["RAZON_ANTERIOR"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.XRAZON_NUEVA = dr["RAZON_NUEVA"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.NRO_TITULO = dr["NRO_TITULO"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.TOMO = dr["TOMO"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.ASIENTO = dr["ASIENTO"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.FECHA_VIGENCIA = DataUtil.StrToDateDMY(dr["FECHA_VIGENCIA"]);
                        obj_TGENM_CAMBIOPROPIETARIOPA.FECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TGENM_CAMBIOPROPIETARIOPA;

                }
            }
        }


        /*Permite obtener el detalle del ultimo cambio de propietario (Datos Inscripcion / partida / fecha Sunarp)*/
        public T_GENM_CAMBIO_PROPIETARIO_PA prd_last_cambio_propietario(string CONTREGISTRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_last_cambio_propietario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(CONTREGISTRO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Cambio_Propietario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CAMBIO_PROPIETARIO_PA obj_TGENM_CAMBIOPROPIETARIOPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                        obj_TGENM_CAMBIOPROPIETARIOPA.Pagina = Convert.ToInt32(dr["ROWNUM"].ToString().Trim());
                        obj_TGENM_CAMBIOPROPIETARIOPA.CONTREGISTRO = Convert.ToInt32(dr["CONTREGISTRO"].ToString().Trim());
                        obj_TGENM_CAMBIOPROPIETARIOPA.ID_TIPO_CAMBIO_PA = Convert.ToInt32(dr["ID_TIPO_CAMBIO_PA"].ToString().Trim());
                        obj_TGENM_CAMBIOPROPIETARIOPA.XTIPOCAMBIOPA = dr["DESC_CAMBIO"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.DICTAMEN = dr["DICTAMEN"].ToString().Trim();
                        obj_TGENM_CAMBIOPROPIETARIOPA.FECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TGENM_CAMBIOPROPIETARIOPA;

                }
            }
        }


    }
}
