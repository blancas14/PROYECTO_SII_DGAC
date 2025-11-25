$(function () {
    
    $("#frmSaveListaVerificacion").submit(function (e) {
        e.preventDefault();

        var oInicio = {
            XID_INICIO_LV: $("#XID_INICIO_LV").val(),
            XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").val(),
            DESC_DIA: $("#DESC_DIA").val(),
            DESC_MES: $("#DESC_MES").val(),
            DESC_ANIO: $("#DESC_ANIO").val(),
            FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/ConfiguracionPV/SaveInicioLista",
            contentType: "application/json",
            data: JSON.stringify(oInicio),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    desbloqObject();
                    errorAddModelo("divError", "ulListaError", data.errores);
                    return;
                }

                desbloqObject();

                bootbox.alert({
                    message: '<h4 class="text-center">' + data.Message + '</h4>',
                    callback: function () {
                        bloquoteObject();
                        $(location).prop("href", "/ConfiguracionPV/IndexLV");
                    }
                });
            }
        });
    });

});