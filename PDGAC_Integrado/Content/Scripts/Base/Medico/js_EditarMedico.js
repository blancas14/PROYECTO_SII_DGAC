$(document).ready(function () {
    $("#XID_ESPECIALIDAD_MEDICO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
});

function validDatosMedico() {
    $(".valError").removeClass("valError");

    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar el nombre del médico" }] })
    }
    if (flg) {
        $("#divErrorMedico").hide();
    }
    else {
        $("#divErrorMedico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMedico"></ul>');
        errorAddJS("divErrorMedico", "ulListaErrorMedico", objData)
    }
    return flg;
}

$("#btnRegistrarMedico").bind("click", function () {
    var formData = new FormData();
    var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
        formData.append("Documento_Adjunto", file);
    }

    if (validDatosMedico()) {
        var cbEspecialidadMedico = $("#XID_ESPECIALIDAD_MEDICO").data("kendoComboBox");
        formData.append("XID_MEDICO", $("#XID_MEDICO").val().trim());
        formData.append("DESCRIPCION", $("#DESCRIPCION").val().trim());
        formData.append("XID_ESPECIALIDAD_MEDICO", cbEspecialidadMedico.value());
        formData.append("RUTA_FILE", $("#RUTA_FILE").val());
        formData.append("FLG_ESTADO", $('#FLG_ESTADO').is(':checked') == true ? true : false);

        $.ajax({
            type: 'POST',
            url: '/Medico/SaveMedico',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMedico", "ulListaErrorMedico", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridMedico();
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