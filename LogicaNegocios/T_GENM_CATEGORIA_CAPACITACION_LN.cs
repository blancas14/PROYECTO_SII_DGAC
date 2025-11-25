using AccesoDatos;
using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GENM_CATEGORIA_CAPACITACION_LN
    {
        public Dictionary<string, object> PRD_INSERT_CONFIG_CATEGORIA(T_GENM_CATEGORIA_CAPACITACION o_TGENM_CATEGORIA_CAPACITACION)
        {
            return new T_GENM_CATEGORIA_CAPACITACION_DA().PRD_INSERT_CONFIG_CATEGORIA(o_TGENM_CATEGORIA_CAPACITACION);
        }
        public T_GENM_CATEGORIA_CAPACITACION PRD_MSELECT_HCATEGORIA(string XID_CATEGORIA_CAPACITACION)
        {
            return new T_GENM_CATEGORIA_CAPACITACION_DA().PRD_MSELECT_HCATEGORIA(XID_CATEGORIA_CAPACITACION);
        }
        public List<T_GENM_CATEGORIA_CAPACITACION> PRD_VIEW_PROG_ENTRENAMIENTO(string XID_TRABAJADOR)
        {
            List<T_GENM_CATEGORIA_CAPACITACION> l_Result = new List<T_GENM_CATEGORIA_CAPACITACION>();
            T_GENM_CATEGORIA_CAPACITACION obj_Result = null;
            List<T_GENM_CATEGORIA_CAPACITACION>  l_Entrenamiento = new T_GENM_CATEGORIA_CAPACITACION_DA().PRD_VIEW_PROG_ENTRENAMIENTO(XID_TRABAJADOR);

            int CoordinacionTecnica = 0;

            if (l_Entrenamiento.Count > 0)
            {
                foreach (T_GENM_CATEGORIA_CAPACITACION item in l_Entrenamiento)
                {
                    if(item!= null)
                    {
                        if (!(item.FLG_GENERICO && item.ID_INSPECTOR==0))
                        {
                            obj_Result = new T_GENM_CATEGORIA_CAPACITACION();
                            obj_Result.XID_CATEGORIA_CAPACITACION = item.XID_CATEGORIA_CAPACITACION;
                            obj_Result.ID_CATEGORIA_CAPACITACION = item.ID_CATEGORIA_CAPACITACION;
                            obj_Result.DESC_CATEGORIA = item.DESC_CATEGORIA;
                            obj_Result.ORDEN = item.ORDEN;
                            obj_Result.ID_CATEGORIA_ORIGEN = item.ID_CATEGORIA_ORIGEN;
                            obj_Result.FLG_FRECUENCIA = item.FLG_FRECUENCIA;
                            obj_Result.FRECUENCIA = item.FRECUENCIA;
                            obj_Result.FLG_GENERICO = item.FLG_GENERICO;
                            obj_Result.XID_CAPACITACION_PERSONAL = item.XID_CAPACITACION_PERSONAL;
                            obj_Result.ID_CAPACITACION_PERSONAL = item.ID_CAPACITACION_PERSONAL;
                            obj_Result.STR_FEC_CAPACITACION = item.STR_FEC_CAPACITACION;
                            obj_Result.STR_FEC_VIGENCIA = item.STR_FEC_VIGENCIA;
                            obj_Result.STR_FEC_ALERTA = item.STR_FEC_ALERTA;
                            obj_Result.ID_INSPECTOR = item.ID_INSPECTOR;

                            obj_Result.ID_COORDINACION_TECNICA = item.ID_COORDINACION_TECNICA;

                            obj_Result.SEMAFORO = "White"; //BLANCO

                            try
                            {

                                if (obj_Result.FLG_FRECUENCIA)
                                {
                                    //Para Inspectores
                                    if (obj_Result.FLG_GENERICO)
                                        //Soy Inspector
                                        if (obj_Result.ID_INSPECTOR > 0)
                                            //Tiene Frecuencia
                                            if (obj_Result.FLG_FRECUENCIA)
                                                obj_Result.SEMAFORO = AnalizaEntrenamiento(obj_Result);
                                            //No Tiene Frecuencia
                                            else
                                                obj_Result.SEMAFORO = AnalizaEntrenamiento(obj_Result);
                                        //No soy Inspector
                                        else if (obj_Result.ID_INSPECTOR == 0)
                                            obj_Result.SEMAFORO = "White";

                                    //Para Todos
                                    if (!obj_Result.FLG_GENERICO)
                                        obj_Result.SEMAFORO = AnalizaEntrenamiento(obj_Result);
                                }
                                else{
                                    if(obj_Result.ID_CAPACITACION_PERSONAL>0)
                                    {
                                        obj_Result.SEMAFORO = "#95cd95"; //VERDE
                                    }
                                }

                            }
                            catch (Exception)
                            {
                                obj_Result.SEMAFORO = "White"; //BLANCO
                            }


                            l_Result.Add(obj_Result);

                            
                        }
                        

                        
                    }
                }
            }

            //ANALIZA CONDICION EN AVSEC
            if (l_Result.Count() > 0)
                l_Result = UpdateVariantes(l_Result, CoordinacionTecnica);

            return l_Result;
        }

        private string AnalizaEntrenamiento(T_GENM_CATEGORIA_CAPACITACION obj)
        {
            string Semaforo = "";

            try
            {

                if(obj.FLG_FRECUENCIA && obj.ID_CAPACITACION_PERSONAL==0)
                    Semaforo = "#ec3f51";  //ROJO
                else
                {
                    DateTime fec_Capacitacion = Convert.ToDateTime(obj.STR_FEC_CAPACITACION);
                    DateTime fec_Vigencia = Convert.ToDateTime(obj.STR_FEC_VIGENCIA);
                    DateTime fec_Alerta = Convert.ToDateTime(obj.STR_FEC_ALERTA);

                    if (DateTime.Now >= fec_Capacitacion && DateTime.Now < fec_Alerta)
                        Semaforo = "#95cd95"; //VERDE
                    else if (DateTime.Now >= fec_Alerta && DateTime.Now < fec_Vigencia)
                        Semaforo = "#ee9851"; //NARANJA
                    else if (DateTime.Now >= fec_Vigencia)
                        Semaforo = "#ec3f51"; //ROJO
                }

                
                
            }
            catch (Exception)
            {
                Semaforo = "White"; //BLANCO
            }

            return Semaforo;
        }

        private List<T_GENM_CATEGORIA_CAPACITACION> UpdateVariantes(List<T_GENM_CATEGORIA_CAPACITACION> l_Result, int CoordinacionTecnica)
        {
            List<T_GENM_CATEGORIA_CAPACITACION> LUpdate = new List<T_GENM_CATEGORIA_CAPACITACION>();

            string semaforo_cat_7 = string.Empty;
            semaforo_cat_7 = "White";
            foreach (T_GENM_CATEGORIA_CAPACITACION item in l_Result.OrderBy(p=>p.ID_CATEGORIA_CAPACITACION))
            {
                
                //bool visible = true;


                //Condicion 2 : para todos los inspectores => la categoria ("7") debe ser visible si:
                //              - tiene asociado un curso
                //              - cuando se supere la frecuencia de la categoria ("5") (a los 24 Meses según AVSEC , a los 12 meses según las demás C.T.)

                int Count_Cap_7 = l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 7).Count();

                if (Count_Cap_7>0)
                {
                    if (l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 7).First().ID_CAPACITACION_PERSONAL == 0)
                    {
                        if (item.ID_CATEGORIA_CAPACITACION == 5 && item.SEMAFORO.Equals("White"))
                        {
                            if (l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 7).First().ID_CAPACITACION_PERSONAL > 0)
                                semaforo_cat_7 = l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 7).First().SEMAFORO;
                            else if (l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 7).First().ID_CAPACITACION_PERSONAL == 0)
                                semaforo_cat_7 = "White";
                        }
                        else if (item.ID_CATEGORIA_CAPACITACION == 5 && !item.SEMAFORO.Equals("White"))
                        {
                            int frecuencia = DataUtil.ObjectToInt32(l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 7 && p.FLG_FRECUENCIA == true).First().FRECUENCIA);

                            if (frecuencia > 0)
                            {

                                DateTime fec_Capacitacion = Convert.ToDateTime(l_Result.Where(p => p.ID_CATEGORIA_CAPACITACION == 5).First().STR_FEC_CAPACITACION);
                                DateTime fec_inicio = fec_Capacitacion.AddMonths(frecuencia);
                                DateTime fec_Alerta = fec_inicio.AddMonths((int)EnumNotificacionCurso.PLAZO_NOTIFICACION * -1);

                                if (DateTime.Now >= fec_Capacitacion && DateTime.Now < fec_Alerta)
                                    semaforo_cat_7 = "White"; //BLANCO
                                else if (DateTime.Now >= fec_Alerta && DateTime.Now < fec_inicio)
                                    semaforo_cat_7 = "#ee9851"; //NARANJA
                                else if (DateTime.Now >= fec_inicio)
                                    semaforo_cat_7 = "#ec3f51"; //ROJO
                            }
                            else
                            {
                                semaforo_cat_7 = "White"; //BLANCO
                            }
                        }

                        if (item.ID_CATEGORIA_CAPACITACION == 7)
                        {
                            item.SEMAFORO = semaforo_cat_7;
                        }
                    }
                }

                LUpdate.Add(item);                
            }


            //Condición 1 : para Inspectores de AVSEC => la categoria "4" no se debe visualizar
            //Condición 2 : para Inspectores de AERONAVEGABILIDAD => la categoria "4" no se debe visualizar
            if(LUpdate.Count()>0)
                if (l_Result.First().ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    LUpdate.RemoveAll(p => p.ID_CATEGORIA_CAPACITACION == 4);
                    LUpdate.RemoveAll(p => p.ID_CATEGORIA_CAPACITACION == 6);
                }
                if (l_Result.First().ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    LUpdate.RemoveAll(p => p.ID_CATEGORIA_CAPACITACION == 4);
                }

            return LUpdate;
        }

    }
}
