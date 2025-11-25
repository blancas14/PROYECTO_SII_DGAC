
$(document).ready(function () {

        var _Cant_Acti = $("#gridReuniones").data("kendoGrid").dataSource.data().length
        var msg_condicion = "";
        if (_Cant_Acti == 1)
        {
            $(".divMesage").show();
            msg_condicion = "La actual Fase de Certificación presenta " + _Cant_Acti + " reunión.";
            $("#p_mesage").html(msg_condicion);
        }
        if (_Cant_Acti > 1) {
        $(".divMesage").show();
        msg_condicion = "La actual Fase de Certificación presenta " + _Cant_Acti + " reuniones.";
        $("#p_mesage").html(msg_condicion);
        }
        
        

        $("#XFEC_INICIO_PROCESO").kendoDatePicker({
            max: new Date()
        });

        $("#XFEC_INICIO_PROCESO").kendoMaskedTextBox({
            mask: "00/00/0000"
        });


        var maxLength = 250;
        $('#OBSERVACION_PROCESO').keyup(function () {
            var length = $(this).val().length;
            var length = maxLength - length;
            $('#chars').text(length + ' caracteres restantes');
        });

        $("#SAVE_CANCELACION").submit(function (e) {
            $(".valError").removeClass("valError");
            var formData = new FormData(document.getElementById("SAVE_CANCELACION"));

            e.preventDefault();

            $.ajax({
                type: 'POST',
                url: "/PreSolicitud/EliminarProceso",
                data: formData,
                dataType: "json",
                contentType: false,
                processData: false,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorSaveCancelacion", "ulListaErrorSaveCancelacion", data.errores);
                    } else {
                        $(location).attr("href", "/procesocerti/Index"); º
                    }
                    desbloqObject();
                }
            });
        });

});


