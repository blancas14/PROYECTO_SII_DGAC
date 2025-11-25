$(function () {

    $("#frmSavePlanVigilancia").submit(function (e) {
        e.preventDefault();

        var oContador = {
            XID_CONTADOR_PLAN_VIGILANCIA: $("#XID_CONTADOR_PLAN_VIGILANCIA").val(),
            XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ANIO: $("#ANIO").val(),
            NUMERO: $("#NUMERO").val(),
            SIGLAS: $("#SIGLAS").val(),
            ABREVIATURA_COORDINACION: $("#ABREVIATURA_COORDINACION").val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/ConfiguracionPV/SavePlanVigilancia",
            contentType: "application/json",
            data: JSON.stringify(oContador),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                
                if (!data.Rpta) {
                    desbloqObject();
                    errorAddModelo("divError", "ulListaError", data.Errors);
                    return;
                }

                desbloqObject();

                bootbox.alert({
                    message: '<h4 class="text-center">' + data.Message + '</h4>',
                    callback: function () {
                        bloquoteObject();
                        $(location).prop("href", "/ConfiguracionPV/IndexPV");
                    }
                });
            }
        });
    });

});