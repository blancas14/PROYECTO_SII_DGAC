$(document).ready(function () {
    var fecha = new Date();
    var anio = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    $("#o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA_FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD_FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });

    if ($("#XID_FABRICANTE_PA").val().trim() == null || $("#XID_FABRICANTE_PA").val().trim() == "") {
        $("#XID_FABRICANTE_PA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
        $(`#XID_FABRICANTE_PA`).prop("disabled", true);
    }

    if ($("#XID_MODELO_TIPO_AERONAVE_PA").val().trim() == null || $("#XID_MODELO_TIPO_AERONAVE_PA").val().trim() == "") {
        $("#XID_MODELO_TIPO_AERONAVE_PA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
        $(`#XID_MODELO_TIPO_AERONAVE_PA`).prop("disabled", true);
    }

    if ($("#MATRICULA").val().trim() == null || $("#MATRICULA").val().trim() == "") {
        $(`#MATRICULA`).prop("disabled", false);
    }
    else {
        $(`#MATRICULA`).prop("disabled", true);
    }

    if ($("#PESO_BASICO_VACIO").val().trim() == null || $("#PESO_BASICO_VACIO").val().trim() == "") {
        $(`#PESO_BASICO_VACIO`).prop("disabled", false);
    }
    else {
        $(`#PESO_BASICO_VACIO`).prop("disabled", true);
    }
});

function validDatosPrevalidacionAeronavePv() {
    $(".valError").removeClass("valError");

    var objData = [];
    var flg = true;

    if ($("#XID_FABRICANTE_PA").val() == null || $("#XID_FABRICANTE_PA").val() == "") {
        flg = false;
        $('[aria-owns="XID_FABRICANTE_PA_listbox"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo fabricante es obligatorio." : "The manufacturer field is required.";
        objData.push({ "XID_FABRICANTE_PA": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#XID_MODELO_TIPO_AERONAVE_PA").val() == null || $("#XID_MODELO_TIPO_AERONAVE_PA").val() == "" || $("#XID_PAIS_EMISION option:selected").text() == "-") {
        flg = false;
        $('[aria-owns="XID_MODELO_TIPO_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo modelo es obligatorio." : "The model field is required.";
        objData.push({ "XID_MODELO_TIPO_AERONAVE_PA": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#MATRICULA").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar una matrícula." : "You must enter a registration.";
        objData.push({ "MATRICULA": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#PESO_BASICO_VACIO").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar el peso de la aeronave vacía." : "You must enter the weight of the empty aircraft.";
        objData.push({ "PESO_BASICO_VACIO": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_VENCIMIENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_VENCIMIENTO_dateview"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar la fecha de vencimiento del seguro." : "You must enter the insurance expiration date.";
        objData.push({ "o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_VENCIMIENTO": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("CERTIFICADO_MATRICULA").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar el certificado de matrícula." : "The registration certificate must be attached.";
        objData.push({ "CERTIFICADO_MATRICULA": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("CERTIFICADO_AERONAVEGABILIDAD").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar el certificado de aeronavegabilidad." : "The airworthiness certificate must be attached.";
        objData.push({ "CERTIFICADO_AERONAVEGABILIDAD": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("SEGURO").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar el seguro de la aeronave." : "Aircraft insurance must be attached.";
        objData.push({ "SEGURO": [{ ErrorMessage: errorMessage }] })
    }
    if (flg) {
        $("#divErrorPrevalidacionAeronavePv").hide();
    }
    else {
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede grabar" : "Can't record";
        $("#divErrorPrevalidacionAeronavePv").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorPrevalidacionAeronavePv"></ul>');
        errorAddJS("divErrorPrevalidacionAeronavePv", "ulListaErrorPrevalidacionAeronavePv", objData)
    }
    return flg;
}

$("#btnRegistrarPrevalidacionAeronavePv").bind("click", function () {
    var formData = new FormData();
    var totalFilesCertMatricula = document.getElementById("CERTIFICADO_MATRICULA").files.length;
    var totalFilesCertAeronavegabilidad = document.getElementById("CERTIFICADO_AERONAVEGABILIDAD").files.length;
    var totalFilesSeguro = document.getElementById("SEGURO").files.length;

    for (var i = 0; i < totalFilesCertMatricula; i++) {
        var file = document.getElementById("CERTIFICADO_MATRICULA").files[i];
        formData.append("Certificado_Matricula", file);
    }
    for (var i = 0; i < totalFilesCertAeronavegabilidad; i++) {
        var file = document.getElementById("CERTIFICADO_AERONAVEGABILIDAD").files[i];
        formData.append("Certificado_Aeronavegabilidad", file);
    }
    for (var i = 0; i < totalFilesSeguro; i++) {
        var file = document.getElementById("SEGURO").files[i];
        formData.append("Seguro", file);
    }

    if (validDatosPrevalidacionAeronavePv()) {
        //formData.append("XID_VERIFICA_AERONAVE_PV", $("#XID_VERIFICA_AERONAVE_PV").val().trim());
        //formData.append("MATRICULA", $("#MATRICULA").val().trim());
        //formData.append("RUTA_FILE", $("#RUTA_FILE").val());
        //formData.append("FLG_ESTADO", $('#FLG_ESTADO').is(':checked') == true ? true : false);


        formData.append("XID_PV_PREVALIDAR_AERONAVE", $("#XID_PV_PREVALIDAR_AERONAVE").val().trim());
        formData.append("XID_FABRICANTE_PA", $("#XID_FABRICANTE_PA").val().trim());
        formData.append("XID_MODELO_TIPO_AERONAVE_PA", $("#XID_MODELO_TIPO_AERONAVE_PA").val().trim());
        formData.append("MATRICULA", $("#MATRICULA").val().trim());
        formData.append("PESO_BASICO_VACIO", $("#PESO_BASICO_VACIO").val().trim());
        formData.append("XID_PV_ESTADO_PREVALIDACION", $("#XID_PV_ESTADO_PREVALIDACION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_EMISION", $("#o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA_FECHA_EMISION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_EMISION", $("#o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD_FECHA_EMISION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_EMISION", $("#o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_EMISION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_VENCIMIENTO", $("#o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA_FECHA_VENCIMIENTO").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_VENCIMIENTO", $("#o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD_FECHA_VENCIMIENTO").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_VENCIMIENTO", $("#o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE_FECHA_VENCIMIENTO").val().trim());

        $.ajax({
            type: 'POST',
            url: '/PrevalidacionPV/SavePrevalidacionAeronavePv',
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
                    errorAddModelo("divErrorPrevalidacionAeronavePv", "ulListaErrorPrevalidacionAeronavePv", data.errores);
                } else {
                    var mensaje;
                    if ($("#XID_PV_PREVALIDAR_AERONAVE").val() == "") {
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