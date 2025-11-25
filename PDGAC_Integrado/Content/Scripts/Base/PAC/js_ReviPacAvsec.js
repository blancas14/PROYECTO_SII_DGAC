$(function () {

    cargarDiscrepancia(1);

});

function cargarDiscrepancia(indice) {

    var index = $('#XID_OFICIO_INSPECCION').val();


    $.ajax({
        type: 'GET',
        url: '/PAC/MostrarRevision',
        datatype: "html",
        data: { Index: index, Indice: indice },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#hdnIndiceActual').val(indice);
            $('#divReviDiscrepancia').html(data);



            $('#divReviDiscrepancia').on('change', 'input[name="o_T_GEND_REVISION_PAC_DS.ID_ESTADO_REV_PAC_DS"]', function () {
                mostrarMotivo();
            });

            var maxLength = 4000;
            $("#COMENTARIO").keyup(function () {
                var length = $(this).val().length;
                var length = maxLength - length;
                $('#charsPlan').text(length + ' caracteres restantes');
            });

            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });

}

function cargarSiguiente() {
    var actual = parseInt($('#hdnIndiceActual').val());
    cargarDiscrepancia(actual + 1);
}

function cargarAnterior() {
    var actual = parseInt($('#hdnIndiceActual').val());
    cargarDiscrepancia(actual - 1);
}

function mostrarMotivo() {
    var rechazado = $('#radioRechazado').is(':checked');
    if (rechazado) {
        $('#motivoRechazoContainer').show();
    } else {
        $('#motivoRechazoContainer').hide();
    }
}


function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var radios = $("input[name='o_T_GEND_REVISION_PAC_DS.ID_ESTADO_REV_PAC_DS']");
    var radioSeleccionado = radios.filter(":checked").val();
    if (!radioSeleccionado) {
        flg = false;
        radios.closest("label.radio-inline").addClass("valError");
        objData.push({ "ESTADO_PLAN": [{ ErrorMessage: "Debe seleccionar el estado del plan." }] });
    }

    if (radioSeleccionado == "2") {
        if ($("#COMENTARIO").val().trim() === "") {
            flg = false;
            $("#COMENTARIO").parents("span").addClass("valError");
            objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar el motivo del rechazo." }] });
        }
    }


    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}


function guardarRevision(indice, flg_btn) {

    if (!valida()) {
        return;
    }

    var T_GENM_PAC_DS = {
        XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val(),
        INDICE: indice,
        FLG_ENVIAR: flg_btn
    }
    console.log(T_GENM_PAC_DS);

    var T_GEND_DISCREPANCIA_PAC_DS = {
        XID_DISCREPANCIA_PAC_DS: $("#XID_DISCREPANCIA_PAC_DS").val(),
        ID_DISCREPANCIA: $("#ID_DISCREPANCIA").val()
    }
    console.log(T_GEND_DISCREPANCIA_PAC_DS);

    var T_GEND_REVISION_PAC_DS = {
        XID_REVISION_PAC_DS: $("#XID_REVISION_PAC_DS").val(),
        XID_DISCREPANCIA_PAC_DS: $("#XID_DISCREPANCIA_PAC_DS").val(),
        ID_ESTADO_REV_PAC_DS: $('input[name="o_T_GEND_REVISION_PAC_DS.ID_ESTADO_REV_PAC_DS"]:checked').val(),
        COMENTARIO: $("#COMENTARIO").val()
    }
    console.log(T_GEND_REVISION_PAC_DS);

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/PAC/SaveRevision",
        contentType: "application/json",
        data: JSON.stringify({
            o_T_GENM_PAC_DS: T_GENM_PAC_DS,
            o_T_GEND_DISCREPANCIA_PAC_DS: T_GEND_DISCREPANCIA_PAC_DS,
            o_T_GEND_REVISION_PAC_DS: T_GEND_REVISION_PAC_DS
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                if (data.envio) {
                    bootbox.alert({
                        message: "<b>" + data.mensaje + "</b>",
                        callback: function () {
                            window.location.href = "/PAC/AdminAvsec";
                        }
                    });
                } else {
                    if (flg_btn == 0) {
                        bootbox.alert({
                            message: "<b>" + data.mensaje + "</b>",
                            callback: function () {
                                cargarDiscrepancia(parseInt(data.indice) + 1);
                            }
                        });
                    } else {
                        bootbox.alert({
                            message: "<b>" + data.mensaje + "</b>"
                        });
                    }

                }

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });


}

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/PAC/DownloadAdjuntos?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}
