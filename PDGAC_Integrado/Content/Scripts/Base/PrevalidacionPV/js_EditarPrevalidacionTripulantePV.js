$(document).ready(function () {
    var fecha = new Date();
    var anio = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    $("#o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_EMISION").css("width", "100%").kendoDatePicker({
        max: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });
    $("#o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        min: new Date(anio, parseInt(mm) - 1, parseInt(dia))
    });

    $(".kendoComboBox").css("width", "100%").kendoComboBox({
        filter: "contains"
    });

    if ($("#XID_TIPO_LICENCIA").val().trim() == null || $("#XID_TIPO_LICENCIA").val().trim() == "") {
        $("#XID_TIPO_LICENCIA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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
        $(`#XID_TIPO_LICENCIA`).prop("disabled", true);
    }

    if ($("#XID_PAIS_EMISION").val().trim() == null || $("#XID_PAIS_EMISION").val().trim() == "") {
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
    }
    else {
        $(`#XID_PAIS_EMISION`).prop("disabled", true);
    }
    $("#XID_PAIS_EMISION").data("kendoComboBox").bind("change", function () {
        bloquearDesbloquearNombre();
    });

    if ($("#NUMERO_LICENCIA").val().trim() == null || $("#NUMERO_LICENCIA").val().trim() == "") {
        $(`#NUMERO_LICENCIA`).prop("disabled", false);
    }
    else {
        $(`#NUMERO_LICENCIA`).prop("disabled", true);
    }

    $("#btnSearchTripulante").click(function () {
        GetInfoTripulante();
    })

    $("#btnRefreshTripulante").click(function () {
        limpiarTripulante();
    });

    $("#botonesBusqueda").hide();
});

function validDatosPrevalidacionTripulantePv() {
    $(".valError").removeClass("valError");

    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_LICENCIA").val() == null || $("#XID_TIPO_LICENCIA").val() == "" || $("#XID_TIPO_LICENCIA option:selected").text() == "--") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo tipo de licencia es obligatorio." : "The license type field is required.";
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FABRICANTE_PA": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#XID_PAIS_EMISION").val() == null || $("#XID_PAIS_EMISION").val() == "" || $("#XID_PAIS_EMISION option:selected").text() == "-") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo nacionalidad es obligatorio." : "The nationality field is required.";
        $('[aria-owns="XID_PAIS_EMISION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PAIS_EMISION": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#NUMERO_LICENCIA").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo número de licencia es obligatorio." : "The license number field is required.";
        objData.push({ "NUMERO_LICENCIA": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#NOMBRE").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo nombre es obligatorio." : "The name field is required.";
        objData.push({ "NOMBRE": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#APELLIDO_PATERNO").val().trim() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo apellido paterno es obligatorio." : "The lastname field is required.";
        objData.push({ "APELLIDO_PATERNO": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_VENCIMIENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_VENCIMIENTO_dateview"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar el vencimiento de la licencia." : "You must enter the license expiration.";
        objData.push({ "o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_VENCIMIENTO": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_VENCIMIENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_VENCIMIENTO_dateview"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar el vencimiento del apto médico." : "You must enter the expiration of the medical certificate.";
        objData.push({ "o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_VENCIMIENTO": [{ ErrorMessage: errorMessage }] })
    }
    if ($("#o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_VENCIMIENTO").val().trim() == "") {
        flg = false;
        $('[aria-owns="o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_VENCIMIENTO_dateview"]').parents("span").addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Debe ingresar el vencimiento de la competencia lingüística." : "You must enter the expiration of the language proficiency.";
        objData.push({ "o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_VENCIMIENTO": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("LICENCIA").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar la licencia." : "License must be attached.";
        objData.push({ "LICENCIA": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("APTO_MEDICO").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar el apto médico." : "The medical certificate must be attached.";
        objData.push({ "APTO_MEDICO": [{ ErrorMessage: errorMessage }] })
    }
    if (document.getElementById("COMPETENCIA_LINGUISTICA").files.length == 0) {
        flg = false;
        $('.input-group.file-caption-main').addClass("valError");
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar la competencia lingüística." : "Linguistic competence must be attached.";
        objData.push({ "COMPETENCIA_LINGUISTICA": [{ ErrorMessage: errorMessage }] })
    }
    if (flg) {
        $("#divErrorPrevalidacionTripulantePv").hide();
    }
    else {
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede grabar" : "Can't record";
        $("#divErrorPrevalidacioTripulanteePv").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorPrevalidacionTripulantePv"></ul>');
        errorAddJS("divErrorPrevalidacionTripulantePv", "ulListaErrorPrevalidacionTripulantePv", objData)
    }
    return flg;
}

function ValidaInfoLicencia() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PAIS_EMISION").val() == null || $("#XID_PAIS_EMISION").val() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo nacionalidad es obligatorio." : "The nationality field is required.";
        $('[aria-owns="XID_PAIS_EMISION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PAIS_EMISION": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#XID_TIPO_LICENCIA").val() == null || $("#XID_TIPO_LICENCIA").val() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo tipo de licencia es obligatorio." : "The license type field is required.";
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FABRICANTE_PA": [{ ErrorMessage: errorMessage }] });
    }
    if ($("#NUMERO_LICENCIA").val() == "") {
        flg = false;
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "El campo número de licencia es obligatorio." : "The license number field is required.";
        objData.push({ "NUMERO_LICENCIA": [{ ErrorMessage: errorMessage }] })
    }
    if (!flg) {
        divErrFichaExamen(objData);
    }
    if (flg) {
        $("#divErrorPrevalidacionTripulantePv").hide();
    }
    else {
        var errorMessage = ($('#FLG_INGLES').val() != "True") ? "No se puede grabar" : "Can't record";
        $("#divErrorPrevalidacioTripulanteePv").html('<strong>' + errorMessage + '</strong><ul id="ulListaErrorPrevalidacionTripulantePv"></ul>');
        errorAddJS("divErrorPrevalidacionTripulantePv", "ulListaErrorPrevalidacionTripulantePv", objData)
    }
    return flg;
}

$("#btnRegistrarPrevalidacionTripulantePv").bind("click", function () {
    var formData = new FormData();
    var totalFilesLicencia = document.getElementById("LICENCIA").files.length;
    var totalFilesAptoMedico = document.getElementById("APTO_MEDICO").files.length;
    var totalFilesCompetenciaLinguistica = document.getElementById("COMPETENCIA_LINGUISTICA").files.length;

    for (var i = 0; i < totalFilesLicencia; i++) {
        var file = document.getElementById("LICENCIA").files[i];
        formData.append("Licencia", file);
    }
    for (var i = 0; i < totalFilesAptoMedico; i++) {
        var file = document.getElementById("APTO_MEDICO").files[i];
        formData.append("Apto_Medico", file);
    }
    for (var i = 0; i < totalFilesCompetenciaLinguistica; i++) {
        var file = document.getElementById("COMPETENCIA_LINGUISTICA").files[i];
        formData.append("Competencia_Linguistica", file);
    }

    if (validDatosPrevalidacionTripulantePv()) {
        formData.append("XID_PV_PREVALIDAR_TRIPU", $("#XID_PV_PREVALIDAR_TRIPU").val().trim());
        formData.append("XID_PAIS_EMISION", $("#XID_PAIS_EMISION").val().trim());
        formData.append("XID_LICENCIA", $("#XID_LICENCIA").val().trim());
        formData.append("XID_TIPO_LICENCIA", $("#XID_TIPO_LICENCIA").val().trim());    
        formData.append("NUMERO_LICENCIA", $("#NUMERO_LICENCIA").val().trim());
        formData.append("XID_PERSONAL_AERONAUTICO", $("#XID_PERSONAL_AERONAUTICO").val().trim());
        formData.append("XID_PERSONA_NATURAL", $("#XID_PERSONA_NATURAL").val().trim());
        formData.append("NOMBRE", $("#NOMBRE").val().trim());
        formData.append("APELLIDO_PATERNO", $("#APELLIDO_PATERNO").val().trim());
        formData.append("APELLIDO_MATERNO", $("#APELLIDO_MATERNO").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_EMISION", $("#o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_EMISION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_EMISION", $("#o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_EMISION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_EMISION", $("#o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_EMISION").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_VENCIMIENTO", $("#o_GEND_PV_PREVALIDAR_FILE_LICENCIA_FECHA_VENCIMIENTO").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_VENCIMIENTO", $("#o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO_FECHA_VENCIMIENTO").val().trim());
        formData.append("o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_VENCIMIENTO", $("#o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA_FECHA_VENCIMIENTO").val().trim());

        $.ajax({
            type: 'POST',
            url: '/PrevalidacionPV/SavePrevalidacionTripulantePv',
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
                    errorAddModelo("divErrorPrevalidacionTripulantePv", "ulListaErrorPrevalidacionTripulantePv", data.errores);
                } else {
                    if ($("#XID_PV_PREVALIDAR_TRIPU").val() == "") {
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

function bloquearDesbloquearNombre() {
    var paisEmision = $("#XID_PAIS_EMISION").data("kendoComboBox").text();
    var paisBloqueado = ["PERU"];

    if (paisEmision != '') {
        if (paisBloqueado.includes(paisEmision)) {
            LimpiarPersona();
            $(`#NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO`).prop("disabled", true);
            $("#botonesBusqueda").show();
        }
        else
        {
            LimpiarPersona();
            $(`#NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO`).prop("disabled", false);           
            $("#botonesBusqueda").hide();
        }
    }
}

function GetInfoTripulante() {
    if (ValidaInfoLicencia()) {
        limpiarTripulante();
        $("#divErrorTripulante").hide();
        limpiarError();
        $.ajax({
            dataType: "json",
            url: "/PrevalidacionPV/GetInfoTripulante",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                NUMERO_LICENCIA: $("#NUMERO_LICENCIA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $("#XID_PAIS_EMISION").data("kendoComboBox").enable(false);
                $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(false);
                $("#NUMERO_LICENCIA").toggleDisable();

                if (!data.rpta) {
                    $("#divErrorTripulante").html("");
                    $("#divErrorTripulante").html(data.errores);
                    $("#divErrorTripulante").show();            
                }
                else {
                    $('#XID_LICENCIA').val(data.dato.XID_LICENCIA);
                    $('#XID_PERSONAL_AERONAUTICO').val(data.dato.XID_PERSONAL_AERONAUTICO);
                    $('#XID_PERSONA_NATURAL').val(data.dato.XID_PERSONA_NATURAL);
                    $('#NOMBRE').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
}

function limpiarTripulante() {
    LimpiarPersona();
    $("#XID_PAIS_EMISION").data("kendoComboBox").enable(true);
    $("#XID_TIPO_LICENCIA").data("kendoComboBox").enable(true);
    $("#NUMERO_LICENCIA").toggleEnable();
    $("#NOMBRE").toggleDisable();
    $("#APELLIDO_PATERNO").toggleDisable();
    $("#APELLIDO_MATERNO").toggleDisable();
    $("#divErrorTripulante").html("");
    $("#divErrorTripulante").hide();
}

function LimpiarPersona() {
    $('#XID_LICENCIA').val('');
    $('#XID_PERSONAL_AERONAUTICO').val('');
    $('#XID_PERSONA_NATURAL').val('');
    $("#NOMBRE").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
}

function limpiarError() {
    $("#divErrorTripulante").hide();
    $("#divErrorTripulante").empty("");
}