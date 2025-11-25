using Entidades;
using LogicaNegocios;
using Microsoft.AspNet.SignalR;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Hubs
{
    public class NotificacionHub : Hub
    {
        private static readonly Timer _timer;
        private static readonly object _syncLock = new object();
        private static bool _isRunning = false;
        private static int _tipoNotificacion = 1;

        static NotificacionHub()
        {
            _timer = new Timer(EmitirNotificaciones, null, 0, 10000);
        }

        private static void EmitirNotificaciones(object state)
        {
            if (_isRunning) return;

            lock (_syncLock)
            {
                _isRunning = true;

                try
                {
                    var context = GlobalHost.ConnectionManager.GetHubContext<NotificacionHub>();
                    var logicaNegocios = new T_GENM_NOTIFICACION_DGAC_LN();

                    var notificaciones = logicaNegocios.prd_lista_notificacion_dgac(_tipoNotificacion);

                    foreach (var nueva in notificaciones.l_Notificaciones_Nuevas)
                    {
                        context.Clients.All.recibirNotificacion(new
                        {
                            id = nueva.ID_NOTIFICACION_DGAC,
                            mensaje = nueva.MENSAJE,
                            esNueva = true,
                            ruta = nueva.RUTA,
                            eliminada = false
                        });
                    }

                    foreach (var pendiente in notificaciones.l_Notificaciones_Pendientes)
                    {
                        context.Clients.All.recibirNotificacion(new
                        {
                            id = pendiente.ID_NOTIFICACION_DGAC,
                            mensaje = pendiente.MENSAJE,
                            esNueva = false,
                            ruta = pendiente.RUTA,
                            eliminada = false
                        });
                    }

                    foreach (var procesada in notificaciones.l_Notificaciones_Procesadas)
                    {
                        context.Clients.All.recibirNotificacion(new
                        {
                            id = procesada.ID_NOTIFICACION_DGAC,
                            eliminada = true
                        });
                    }


                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al emitir notificaciones: " + ex.Message);
                }
                finally
                {
                    _isRunning = false;
                }
            }
        }
        public static void ConfigurarTipo(int nuevoTipo)
        {
            lock (_syncLock)
            {
                _tipoNotificacion = nuevoTipo;
                _timer.Change(0, 10000);
            }
        }

        public void NotificacionPendiente(int tipoNotificacion)
        {
            var logicaNegocios = new T_GENM_NOTIFICACION_DGAC_LN();

            // Obtener las notificaciones agrupadas
            var agrupadas = logicaNegocios.prd_lista_notificacion_dgac(tipoNotificacion);

            // Enviar notificaciones nuevas
            foreach (var nueva in agrupadas.l_Notificaciones_Nuevas)
            {
                Clients.Client(Context.ConnectionId).recibirNotificacion(new
                {
                    id = nueva.ID_NOTIFICACION_DGAC,
                    mensaje = nueva.MENSAJE,
                    esNueva = true,
                    ruta = nueva.RUTA,
                    eliminada = false
                });
            }

            // Enviar notificaciones pendientes
            foreach (var pendiente in agrupadas.l_Notificaciones_Pendientes)
            {
                Clients.Client(Context.ConnectionId).recibirNotificacion(new
                {
                    id = pendiente.ID_NOTIFICACION_DGAC,
                    mensaje = pendiente.MENSAJE,
                    esNueva = false,
                    ruta = pendiente.RUTA,
                    eliminada = false
                });
            }

            foreach (var procesada in agrupadas.l_Notificaciones_Procesadas)
            {                
                Clients.Client(Context.ConnectionId).recibirNotificacion(new
                {
                    id = procesada.ID_NOTIFICACION_DGAC,
                    eliminada = true
                });
            }
        }

    }
}
