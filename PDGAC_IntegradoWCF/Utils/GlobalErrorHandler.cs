using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using UtilFactoria.Log;

namespace PDGAC_IntegradoWCF.Utils
{
    public class GlobalErrorHandler : IErrorHandler
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(GlobalErrorHandler));
        
        public bool HandleError(Exception error)
        {
            return true;
        }

        public void ProvideFault(Exception error, MessageVersion version, ref Message fault)
        {
            var newEx = new FaultException("Ocurrió un error");

            MessageFault msgFault = newEx.CreateMessageFault();
            fault = Message.CreateMessage(version, msgFault, newEx.Action);

            _logger.Error("Ocurrió un error", error);
        }
    }
}