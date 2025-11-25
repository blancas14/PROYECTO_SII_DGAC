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

    $("#MATRICULA_AERONAVE").on("input", function () {
        this.value = this.value.toUpperCase();
    });

    $(`#MATRICULA`).prop("disabled", true);

    if ($("#XID_PV_PREVALIDAR_OPSPECS").val().trim() == null || $("#XID_PV_PREVALIDAR_OPSPECS").val().trim() == "") {

        $("#XID_PV_PREVALIDAR_TIT_HAB").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
        $(`#XID_PV_PREVALIDAR_TIT_HAB, #XID_PAIS_EMISION, #XID_PV_CAT_PREVALI_TIPO_ADJ`).prop("disabled", true);
    }
});

function validDatosPrevalidacionEspecificacionOperacionPv() {
    $(".valError").removeClass("valError");

    var objData = [];
    var flg = true;

    if ($("#XID_PV_PREVALIDAR_TIT_HAB").val() == null || $("#XID_PV_PREVALIDAR_TIT_HAB").val() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo certificado asociado es obligatorio." : "The associated certificate field is required.";
        $('[aria-owns="XID_PV_PREVALIDAR_TIT_HAB_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PV_PREVALIDAR_TIT_HAB": [{ ErrorMessage: errorMessage }] });
    }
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
    if ($("#TIPO_OPERACION").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar los tipos de operación." : "You must enter the types of operation.";
        objData.push({ "TIPO_OPERACION": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#TIPO_AERONAVE").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar los tipos de aeronave." : "You must enter the aircraft types.";
        objData.push({ "TIPO_AERONAVE": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#MATRICULA").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar al menos una matrícula en la lista." : "You must enter at least one registration in the list.";
        objData.push({ "MATRICULA": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#AREA_OPERACION").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar las áreas de operación." : "You must enter the areas of operation.";
        objData.push({ "AREA_OPERACION": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("DOCUMENTO_ADJUNTO").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar la documentación correspondiente." : "The corresponding documentation must be attached.";
        objData.push({ "DOCUMENTO_ADJUNTO": [{ ErrorMessage: errorMessage }] })
    }
    if (flg) {
        $("#divErrorPrevalidacionEspecificacionOperacionPv").hide();
    }
    else {
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede grabar" : "Can't record";
        $("#divErrorPrevalidacionEspecificacionOperacionPv").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorPrevalidacionEspecificacionOperacionPv"></ul>');
        errorAddJS("divErrorPrevalidacionEspecificacionOperacionPv", "ulListaErrorPrevalidacionEspecificacionOperacionPv", objData)
    }
    return flg;
}

$("#btnAgregarMatricula").bind("click", function () {
    $("#divErrorMatricula").hide();
    var matriculaAeronave = $("#MATRICULA_AERONAVE").val().trim();
    var listaMatricula = [];

    if ($("#MATRICULA").val().trim() == "") {
        listaMatricula = [];
    }
    else {
        listaMatricula = $("#MATRICULA").val().trim().split(/\s+/);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PrevalidacionPV/AgregarMatriculaAeronave',
        type: 'POST',
        data: JSON.stringify({
            matricula: matriculaAeronave,
            l_matricula: listaMatricula,
            flg_ingles: $('#FLG_INGLES').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);         
            if (!data.rpta) {      
                var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede realizar la acción" : "Cannot perform action";
                $("#divErrorMatricula").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorMatricula"></ul>');
                errorAddModelo("divErrorMatricula", "ulListaErrorMatricula", data.errores);
            } else {
                $("#MATRICULA").val(data.matricula.join(' '));
                $("#MATRICULA_AERONAVE").val('');
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
});

$("#btnEliminarMatricula").bind("click", function () {
    $("#divErrorMatricula").hide();
    var matriculaAeronave = $("#MATRICULA_AERONAVE").val().trim();
    var listaMatricula = [];

    if ($("#MATRICULA").val().trim() == "") {
        listaMatricula = [];
    }
    else {
        listaMatricula = $("#MATRICULA").val().trim().split(/\s+/);
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PrevalidacionPV/EliminarMatriculaAeronave',
        type: 'POST',
        data: JSON.stringify({
            matricula: matriculaAeronave,
            l_matricula: listaMatricula,
            flg_ingles: $('#FLG_INGLES').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede realizar la acción" : "Cannot perform action";
                $("#divErrorMatricula").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorMatricula"></ul>');
                errorAddModelo("divErrorMatricula", "ulListaErrorMatricula", data.errores);
            } else {
                $("#MATRICULA").val(data.matricula.join(' '));
                $("#MATRICULA_AERONAVE").val('');
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
});

$("#btnRegistrarEspecificacionOperacionPv").bind("click", function () {
    var formData = new FormData();
    var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
        formData.append("Documento_Adjunto", file);
    }

    if (validDatosPrevalidacionEspecificacionOperacionPv()) {
        formData.append("XID_PV_PREVALIDAR_OPSPECS", $("#XID_PV_PREVALIDAR_OPSPECS").val().trim());
        formData.append("XID_PV_PREVALIDAR_TIT_HAB", $("#XID_PV_PREVALIDAR_TIT_HAB").val().trim());        
        formData.append("XID_PAIS_EMISION", $("#XID_PAIS_EMISION").val().trim());
        formData.append("XID_PV_CAT_PREVALI_TIPO_ADJ", $("#XID_PV_CAT_PREVALI_TIPO_ADJ").val().trim());
        formData.append("TIPO_OPERACION", $("#TIPO_OPERACION").val().trim());
        formData.append("TIPO_AERONAVE", $("#TIPO_AERONAVE").val().trim());
        formData.append("MATRICULA", $("#MATRICULA").val().trim());
        formData.append("AREA_OPERACION", $("#AREA_OPERACION").val().trim());
        formData.append("FECHA_EMISION", $("#FECHA_EMISION").val().trim());
        formData.append("FECHA_VENCIMIENTO", $("#FECHA_VENCIMIENTO").val().trim());
        //formData.append("RUTA_FILE", $("#RUTA_FILE").val());
        //formData.append("FLG_ESTADO", $('#FLG_ESTADO').is(':checked') == true ? true : false);

        $.ajax({
            type: 'POST',
            url: '/PrevalidacionPV/SavePrevalidacionEspecificacionOperacionPv',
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
                    errorAddModelo("divErrorPrevalidacionEspecificacionOperacionPv", "ulListaErrorPrevalidacionEspecificacionOperacionPv", data.errores);
                } else {
                    var mensaje;
                    if ($("#XID_PV_PREVALIDAR_OPSPECS").val() == "") {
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