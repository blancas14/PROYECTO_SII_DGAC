$(document).ready(function () {
    $(window).load(function () {
    });

    if ($("#FLG_ATENDIDO").val() == "true") {
        $(`#XID_PV_ESTADO_DERIVACION, #OBSERVACION_RESPUESTA`).prop("disabled", true);
    }

    $("#XID_PV_ESTADO_DERIVACION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    var maxLength = 950;
    $('#OBSERVACION_RESPUESTA').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObs1').text(length + ' caracteres restantes');
    });

    $("#docRptaDerivacion").click(function () {
        var nombreFile = $(this).data('nombre-file');
        var url = $(this).data('url') + '?TIPO_AMBITO=' + $("#XID_PV_TIPO_AMBITO").val().trim() + '&FILE=' + encodeURIComponent(nombreFile);
        window.open(url);
    });

    $("#btnRegistrarRespuesta").click(function () {
        var formData = new FormData();
        var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

        for (var i = 0; i < totalFiles; i++) {
            var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
            formData.append("Documento_Adjunto", file);
        }

        if (ValidarDatos()) {
            formData.append("XID_PV_DERIVAR_SOLICITUD", $("#XID_PV_DERIVAR_SOLICITUD").val().trim());
            formData.append("XID_PV_TIPO_AMBITO", $("#XID_PV_TIPO_AMBITO").val().trim());
            formData.append("XID_PV_ESTADO_DERIVACION", $("#XID_PV_ESTADO_DERIVACION").data("kendoComboBox").value());
            formData.append("OBSERVACION_RESPUESTA", $("#OBSERVACION_RESPUESTA").val().trim());
            formData.append("NOMBRE_RAZON_SOCIAL", $("#NOMBRE_RAZON_SOCIAL").val().trim());
            formData.append("FLG_ATENDIDO", $("#FLG_ATENDIDO").val().trim());

            $.ajax({
                datatype: 'json',
                contentType: false,
                processData: false,
                url: '/PvPermisoVuelo/SaveRespuestaDerivacion',
                type: 'POST',
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorAtenderDerivacion", "ulListaErrorAtenderDerivacion", data.errores);
                    } else {
                        var mensaje;
                        if ($("#FLG_ATENDIDO").val() == "false") {
                            mensaje = "Se ha respondido la solicitud con éxito.";
                        }
                        else {
                            mensaje = "Se ha subsanado la solicitud con éxito.";
                        }
                        bootbox.alert({
                            message: '<h4 class="text-center">' + mensaje + '</h4>',
                            callback: function () {
                                bloquoteObject();
                                window.location = "/PvPermisoVuelo/BandejaEvaluador";
                            }
                        });    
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

function ValidarDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PV_ESTADO_DERIVACION").val() == null || $("#XID_PV_ESTADO_DERIVACION").val() == "") {
        flg = false;
        $('[aria-owns="XID_PV_ESTADO_DERIVACION_listbox"]').parents("span").addClass("valError");
        var errorMessage = 'Debe ingresar un estado para la revisión.';
        objData.push({ "XID_PV_ESTADO_DERIVACION": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#OBSERVACION_RESPUESTA").val().trim() == "") {
        flg = false;
        var errorMessage = 'Debe de ingresar una observación a la solicitud, ya sea favorable o no favorable.';
        objData.push({ "OBSERVACION_RESPUESTA": [{ ErrorMessage: errorMessage }] })
    }
    if (flg) {
        $("#divErrorAtenderDerivacion").hide();
    }
    else {
        $("#divErrorAtenderDerivacion").html('<strong>No se puede derivar</strong><ul id="ulListaErrorAtenderDerivacion"></ul>');
        errorAddJS("divErrorAtenderDerivacion", "ulListaErrorAtenderDerivacion", objData)
    }
    return flg;
}