$(document).ready(function () {
    $("#FECHA_NACIMIENTO").css("width", "100%").kendoDatePicker();

    $("#XID_TIPO_DOCUMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                ClearInputDNI();
            }
        }
    });

    $("#XTIPOGENERO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XTIPOESTADOCIVIL").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XPAIS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_NACIONALIDAD").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#btnGuardarUsuario").click(function () {

        SavePersonaNatural();

    });

    //Consulta documento DNI
    $("#ConsultaDNI").click(function () {
        var DNI = $.trim($("#NUMERO_DOCUMENTO").val());
        if (DNI == "") {
            bootbox.alert("<b>Numero de documento no valido.</b>");
        } else {
            $.ajax({
                dataType: "json",
                url: "/RegistrarIDE/Servicios",
                data: {
                    NUMERO_DOCUMENTO: DNI,
                    TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val()
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    $("#APELLIDO_PATERNO").focus();

                    if (!data.rpta) {
                        bootbox.alert(data.errores);
                        LimpiarCampos();
                    } else {
                        var PERSONA_NATURAL = data.data;
                        //$("#div_UBIGEO").show();
                        //$("#div_EstCivil").show();
                        //$("#data_UBIGEO").html(PERSONA_NATURAL.UBIGEO);
                        //$("#data_EstCivil").html(PERSONA_NATURAL.ESTADO_CIVIL);
                        $("#APELLIDO_PATERNO").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                        $("#APELLIDO_MATERNO").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                        $("#NOMBRE").val(PERSONA_NATURAL.NOMBRE);
                        $("#DIRECCION").val(PERSONA_NATURAL.DIRECCION);

                        if ($.trim(PERSONA_NATURAL.XTIPOESTADOCIVIL).length > 0)
                            $("#XTIPOESTADOCIVIL").val(PERSONA_NATURAL.XTIPOESTADOCIVIL);

                        DisabledInputSearchDNI();
                    }
                    desbloqObject();
                }
            });
        }
    });

    $("#RefreshConsulta").click(function () {
        LimpiarCampos();
    });

    $("#btnChangeDireccion").click(function () {
        $("#DIRECCION").prop('disabled', false);
        $("#DIRECCION").focus();
    });

});

function SavePersonaNatural() {

    var T_GENM_PERSONA_NATURAL = {        
        XPERSONANATURAL: $("#XPERSONANATURAL").val(),
        XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
        NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
        APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
        APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
        NOMBRE: $("#NOMBRE").val(),
        XTIPOGENERO: $("#XTIPOGENERO").val(),
        XTIPOESTADOCIVIL: $("#XTIPOESTADOCIVIL").val(),
        FECHA_NACIMIENTO: $("#FECHA_NACIMIENTO").val(),
        TELEFONO: $("#TELEFONO").val(),
        CORREO: $("#CORREO").val(),
        DIRECCION: $("#DIRECCION").val(),
        XPAIS: $("#XPAIS").val(),
        XID_NACIONALIDAD: $("#XID_NACIONALIDAD").val()
    }

    //var T_GENM_USUARIO = {
    //    ID_INSPECTOR: $("#ID_INSPECTOR").val(),
    //    XPERSONA_JURIDICA: $("#XPERSONA_JURIDICA").val(),
    //    LOGIN: $("#LOGIN").val(),
    //    PASSWORD: $("#PASSWORD").val(),
    //    XCARGO: $("#ID_CARGO").val()
    //}
    console.log(T_GENM_PERSONA_NATURAL);
    //console.log(T_GENM_USUARIO);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/RegistrarIDE/SavePersonaIDE',
        type: 'POST',
        data: JSON.stringify({ objPersonaNatural: T_GENM_PERSONA_NATURAL }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {

                $("#contenedor").modal('hide');
                cargarUsuarioIDE();

            }
            desbloqObject();

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

}

function LimpiarCampos() {
    EnabledInputSearchDNI();
    ClearInputDNI();
    ClearInputAll();
}

function DisabledInputSearchDNI() {
    $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(false);
    $("#NUMERO_DOCUMENTO").prop('disabled', true);
    $("#APELLIDO_PATERNO").prop('disabled', true);
    $("#APELLIDO_MATERNO").prop('disabled', true);
    $("#NOMBRE").prop('disabled', true);
    //$("#DIRECCION").prop('disabled', true);
}

function EnabledInputSearchDNI() {
    $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(true);
    $("#NUMERO_DOCUMENTO").prop('disabled', false);
    $("#APELLIDO_PATERNO").prop('disabled', false);
    $("#APELLIDO_MATERNO").prop('disabled', false);
    $("#NOMBRE").prop('disabled', false);
    //$("#DIRECCION").prop('disabled', false);
}

function ClearInputDNI() {
    $("#NUMERO_DOCUMENTO").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#NOMBRE").val('');
    $("#DIRECCION").val('');

    $("#NUMERO_DOCUMENTO").focus();
    //$("#data_UBIGEO").html('');
    //$("#div_UBIGEO").hide();

    //$("#data_EstCivil").html('');
    //$("#div_EstCivil").hide();

}

function ClearInputAll() {
    $("#XTIPOGENERO").data("kendoComboBox").value('');
    $("#XTIPOESTADOCIVIL").data("kendoComboBox").value('');
    $("#TELEFONO").val('');
    $("#CORREO").val('');
    $("#FECHA_NACIMIENTO").val('');

    $("#XPAIS").data("kendoComboBox").value('');
    $("#XID_NACIONALIDAD").data("kendoComboBox").value('');
    //$("#XID_CDEPARTAMENTO").val('');
    //CargarProvincia('');
}