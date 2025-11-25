$(document).ready(function () {
    var fecha = new Date();
    var anio = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    $("#FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });

    $("#FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });

    if ($("#XID_PV_PREVALIDAR_TIT_HAB").val().trim() == null || $("#XID_PV_PREVALIDAR_TIT_HAB").val().trim() == "") {
        
        $("#XID_PAIS_EMISION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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

        $("#XID_PV_CAT_PREVALI_TIPO_ADJ").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
    }
    else {
        $(`#XID_PAIS_EMISION, #XID_PV_CAT_PREVALI_TIPO_ADJ, #CORRELATIVO`).prop("disabled", true);
    }
});

function validDatosPrevalidacionTituloHabilitantePv() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PAIS_EMISION").val() == null || $("#XID_PAIS_EMISION").val() == "" || $("#XID_PAIS_EMISION option:selected").text() == "-") {
        flg = false;
        $('[aria-owns="XID_PAIS_EMISION_listbox"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo país de emisión es obligatorio." : "The country of issue field is required.";
        objData.push({ "XID_PAIS_EMISION": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == null || $("#XID_PV_CAT_PREVALI_TIPO_ADJ").val() == "") {
        flg = false;
        $('[aria-owns="XID_PV_CAT_PREVALI_TIPO_ADJ_listbox"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo tipo de adjunto es obligatorio." : "The attachment type field is required.";
        objData.push({ "XID_PV_CAT_PREVALI_TIPO_ADJ": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#CORRELATIVO").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar el correlativo de la documentación adjunta." : "You must enter the correlative of the attached documentation.";
        objData.push({ "CORRELATIVO": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("DOCUMENTO_ADJUNTO").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar la documentación correspondiente." : "The corresponding documentation must be attached.";
        objData.push({ "DOCUMENTO_ADJUNTO": [{ ErrorMessage: errorMessage }] })
    }
    if (flg) {
        $("#divErrorPrevalidacionTituloHabilitantePv").hide();
    }
    else {
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede grabar" : "Can't record";
        $("#divErrorPrevalidacionTituloHabilitantePv").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorPrevalidacionTituloHabilitantePv"></ul>');
        errorAddJS("divErrorPrevalidacionTituloHabilitantePv", "ulListaErrorPrevalidacionTituloHabilitantePv", objData)
    }
    return flg;
}

$("#btnRegistrarTituloHabilitantePv").bind("click", function () {
    var formData = new FormData();
    var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
        formData.append("Documento_Adjunto", file);
    }

    if (validDatosPrevalidacionTituloHabilitantePv()) {
        formData.append("XID_PV_PREVALIDAR_TIT_HAB", $("#XID_PV_PREVALIDAR_TIT_HAB").val().trim());
        formData.append("XID_PAIS_EMISION", $("#XID_PAIS_EMISION").val().trim());
        formData.append("XID_PV_CAT_PREVALI_TIPO_ADJ", $("#XID_PV_CAT_PREVALI_TIPO_ADJ").val().trim());
        formData.append("CORRELATIVO", $("#CORRELATIVO").val().trim());
        formData.append("FECHA_EMISION", $("#FECHA_EMISION").val().trim());
        formData.append("FECHA_VENCIMIENTO", $("#FECHA_VENCIMIENTO").val().trim());
        //formData.append("RUTA_FILE", $("#RUTA_FILE").val());
        //formData.append("FLG_ESTADO", $('#FLG_ESTADO').is(':checked') == true ? true : false);

        $.ajax({
            type: 'POST',
            url: '/PrevalidacionPV/SavePrevalidacionTituloHabilitantePv',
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
                    errorAddModelo("divErrorPrevalidacionTituloHabilitantePv", "ulListaErrorPrevalidacionTituloHabilitantePv", data.errores);
                } else {
                    var mensaje;
                    if ($("#XID_PV_PREVALIDAR_TIT_HAB").val() == "") {
                        mensaje = ($('#FLG_INGLES').val() != "True") ? "Se ha creado el registro con éxito." : "Registration has been created successfully.";
                    }
                    else {
                        mensaje = ($('#FLG_INGLES').val() != "True") ? "Se ha actualizado el registro con éxito." : "Registry has been updated successfully.";
                    }
                    bootbox.alert({
                        message: '<h4 class="text-center">' + mensaje + '</h4>',
                        callback: function () {
                            bloquoteObject();
                            window.location = "/PrevalidacionPV/Index";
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