$(document).ready(function () {

    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Conforme',
        off: 'No Conforme'
    });
});

function validDatosAtencion() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observacion" }] })
    }
    if (flg) {
        $("#divErrorEvaluacion").hide();
    }
    else {
        $("#divErrorEvaluacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEvaluacion"></ul>');
        errorAddJS("divErrorEvaluacion", "ulListaErrorEvaluacion", objData)
    }

    return flg;

}


$("#btnSaveAtencion").bind("click", function () {

    if (validDatosAtencion()) {


        var formData = new FormData();

        var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

        for (var i = 0; i < totalFiles; i++) {
            var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
            formData.append("Documento_Adjunto", file);
        }

        formData.append("XID_DERIVACION_PERMISO_AUT", $("#XID_DERIVACION_PERMISO_AUT").val());
        formData.append("XID_PERMISO_VUELO", $("#XID_PERMISO_VUELO").val());
        formData.append("OBSERVACION", $("#OBSERVACION").val());
        formData.append("FLG_APROBADO", $('#FLG_ESTADO').is(':checked') == true ? true : false);


        $.ajax({
            type: 'POST',
            url: '/ColaboradorPVN/SaveEvaluacion',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                $("#btnSaveAtencion").prop("disabled", true);
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorEvaluacion", "ulListaErrorEvaluacion", data.errores);
                } else {

                    $(".contenedor").modal("hide");
                    
                    $.ajax({
                        dataType: "json",
                        url: "/TramiteOnline/TestConnection",
                        success: function (data) {
                            ajaxGrid.Refresh();
                        }
                    });


                }
                $("#btnSaveAtencion").prop("disabled", false);
            }
        });


        
    }
});