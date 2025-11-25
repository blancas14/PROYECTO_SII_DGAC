$(document).ready(function () {

    $("#FEC_DESDE_E").kendoDatePicker();
    $("#FEC_DESDE_E").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_HASTA_E").kendoDatePicker();
    $("#FEC_HASTA_E").kendoMaskedTextBox({
        mask: "00/00/0000"
    });


    $("#btnRegistrarEventoExtra").click(function () {
        if (validDatosEvento()) {
            var T_GEND_CALENDARIO_ALERTA_JIAC = {
                XID_CALENDARIO_ALERTA: $("#XID_CALENDARIO_ALERTA").val(),
                FEC_DESDE: $("#FEC_DESDE_E").val(),
                FEC_HASTA: $("#FEC_HASTA_E").val(),
                TITULO: $("#TITULO_E").val(),
                OBSERVACION: $("#OBSERVACION_E").val(),
            }

            console.log(T_GEND_CALENDARIO_ALERTA_JIAC);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/CalendarioJiac/SaveEventoExtra',
                type: 'POST',
                data: JSON.stringify({
                    XID_CALENDARIO_ALERTA:T_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA,
                    FEC_DESDE: T_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE,
                    FEC_HASTA: T_GEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA,
                    TITULO: T_GEND_CALENDARIO_ALERTA_JIAC.TITULO,
                    OBSERVACION: T_GEND_CALENDARIO_ALERTA_JIAC.OBSERVACION
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorSaveUpdate", "ulListaErrorSaveUpdate", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        bootbox.alert("Se actualizo el evento con exito");
                        $("#Calendar").fullCalendar("refetchEvents");
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    });


});


function validDatosEvento() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FEC_DESDE_E").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_DESDE_E").parents("span").addClass("valError");
        objData.push({ "FEC_DESDE_E": [{ ErrorMessage: "Debe ingresar una fecha valida para la Alerta (DESDE)" }] })
    }
    if ($("#FEC_HASTA_E").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_HASTA_E").parents("span").addClass("valError");
        objData.push({ "FEC_HASTA_E": [{ ErrorMessage: "Debe ingresar una fecha valida para la Alerta (HASTA)" }] })
    }
    if ($("#TITULO_E").val().trim() == "") {
        flg = false;
        objData.push({ "TITULO_E": [{ ErrorMessage: "Debe Ingresar una Descripción ara el Evento" }] })
    }

    if (flg) {
        $("#divErrorSaveUpdate").hide();
    }
    else {
        $("#divErrorSaveUpdate").html('<strong>No se puede grabar</strong><ul id="ulListaErrorSaveUpdate"></ul>');
        errorAddJS("divErrorSaveUpdate", "ulListaErrorSaveUpdate", objData)
    }

    return flg;
}