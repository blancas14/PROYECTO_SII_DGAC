$(document).ready(function () {
    $("#btnRefreshRepresentante").hide();
    $("#FECHA_NACIMIENTO").css("width", "100%").kendoDatePicker();

    $("#XID_TIPO_DOCUMENTO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            LimpiarRepresentante();
            $("#NUMERO_DOCUMENTO").val('');
            $("#NOMBRE").toggleDisable();
            $("#APELLIDO_PATERNO").toggleDisable();
            $("#APELLIDO_MATERNO").toggleDisable();
        }
    });

    $("#XPAIS").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_NACIONALIDAD").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_TIPO_GENERO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_TIPO_ESTADO_CIVIL").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    if ($("#XPERSONANATURAL").val().trim() == null || $("#XPERSONANATURAL").val().trim() == "") {
        $("#ID_PERSONA_JURIDICA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
    }
    else {
        $(`#ID_PERSONA_JURIDICA`).prop("disabled", true);
    }

    console.log($("#ID_PERSONA_JURIDICA"));
 
    $("#ID_CARGO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $('#NUMERO_DOCUMENTO').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    $("#btnSearchRepresentante").click(function () {
        _GetInfoRepresentante();
    });

    $("#btnRefreshRepresentante").click(function () {
        _RefreshRepresentante();
    });

    $("#btnSave").click(function () {

        if (validPersona()) {
            if (validInstitution()) {
                saveGeneral();
            }
        }
    });

    $("#btnBack").bind("click", function () {
        url = "/UsuarioPrevalidacion/BandejaUserPrevalidacion";
        window.location = url;
    });

    $("#btnEdit").bind("click", function () {
        $("#PASSWORD").toggleEnable();
        $("#FLG_CLAVE").val(1);
    });

    var Id_Usuario = $("#XUSUARIO").val();

    if (Id_Usuario != "") {
        $("#btnSearchRepresentante").hide();
        $("#btnRefreshRepresentante").show();
        $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(false);
        $("#NUMERO_DOCUMENTO").toggleDisable();
        $("#NOMBRE").toggleDisable();
        $("#APELLIDO_PATERNO").toggleDisable();
        $("#APELLIDO_MATERNO").toggleDisable();
    }
});

function LimpiarRepresentante() {
    $("#NOMBRE").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
}

function _RefreshRepresentante() {
    $("#NOMBRE").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value('');
    $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(true);
    $("#XPAIS").data("kendoComboBox").value('');
    $("#XPAIS").data("kendoComboBox").enable(true);
    $("#NUMERO_DOCUMENTO").val('');
    $("#NUMERO_DOCUMENTO").toggleEnable();
    $("#btnSearchRepresentante").show();
    $("#btnRefreshRepresentante").hide();
}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();

        $.ajax({
            dataType: "json",
            url: "/UsuarioPrevalidacion/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
                XPAIS: $("#XPAIS").data("kendoComboBox").value(),
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosResponsable", "ulListaErrorDatosResponsable", data.errores);
                    if (data.flg_conexion) {
                        //$("#btnAddRepresentante").toggleDisable();
                    } else {
                        $("#NOMBRE").val('');
                        $("#APELLIDO_PATERNO").val('');
                        $("#APELLIDO_MATERNO").val('');
                        $("#NOMBRE").toggleEnable();
                        $("#APELLIDO_PATERNO").toggleEnable();
                        $("#APELLIDO_MATERNO").toggleEnable();
                        $("#btnSearchRepresentante").hide();
                        $("#btnRefreshRepresentante").show();
                        $("#NUMERO_DOCUMENTO").toggleDisable();
                        $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(false);
                    }
                }
                else {
                    $('#NOMBRE').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                    $("#btnSearchRepresentante").hide();
                    $("#btnRefreshRepresentante").show();
                    $("#NUMERO_DOCUMENTO").toggleDisable();
                    $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").enable(false);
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

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var tipoDocumento = $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").text();

    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }
    if (tipoDocumento == "PASAPORTE") {
        if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
            objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el país de procedencia del pasaporte" }] })
        }
    }
    if (flg) {
        $("#divErrorDatosResponsable").hide();
    }
    else {
        $("#divErrorDatosResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosResponsable"></ul>');
        errorAddJS("divErrorDatosResponsable", "ulListaErrorDatosResponsable", objData)
    }
    return flg;
}

function saveGeneral() {
    var T_GENM_PERSONA_NATURAL = {
        XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value(),
        NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
        NOMBRE: $("#NOMBRE").val(),
        APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
        APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
        XPAIS: $("#XPAIS").data("kendoComboBox").value(),
        XID_NACIONALIDAD: $("#XID_NACIONALIDAD").data("kendoComboBox").value(),
        FECHA_NACIMIENTO: $("#FECHA_NACIMIENTO").data("kendoDatePicker").value(),
        ID_TIPO_GENERO: $("#ID_TIPO_GENERO").data("kendoComboBox").value(),
        ID_TIPO_ESTADO_CIVIL: $("#ID_TIPO_ESTADO_CIVIL").data("kendoComboBox").value(),
        DIRECCION: $("#DIRECCION").val(),
        NUM_CELULAR: $("#NUM_CELULAR").val(),
        CORREO: $("#CORREO").val(),
        ID_PERSONA_NATURAL: $("#ID_PERSONA_NATURAL").val(),
        XPERSONANATURAL: $("#XPERSONANATURAL").val()
    }

    var T_GENM_USUARIO = {
        ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
        ID_CARGO: $("#ID_CARGO").data("kendoComboBox").value(),
        XUSUARIO: $("#XUSUARIO").val(),
        ID_CONTACTO: $("#ID_CONTACTO").val()
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/UsuarioPrevalidacion/SaveUsuarioPrevalidacion',
        type: 'POST',
        data: JSON.stringify({ objPersona: T_GENM_PERSONA_NATURAL, objUsuario: T_GENM_USUARIO }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                var mensaje;
                if ($("#ID_PERSONA_NATURAL").val() == "0") {
                    mensaje = 'Se ha creado el registro con éxito';
                }
                else {
                    mensaje = 'Se ha actualizado el registro con éxito';
                }
                bootbox.alert({
                    message: '<h4 class="text-center">' + mensaje + '</h4>',
                    callback: function () {
                        bloquoteObject();
                        window.location = "/UsuarioPrevalidacion/BandejaUserPrevalidacion";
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

function validPersona() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var regex = /^(\+?\d+)$/;

    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] })
        $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").focus();
    }
    if ($("#NUMERO_DOCUMENTO").val() == "") {
        flg = false;
        $("#NUMERO_DOCUMENTO").parents("span").addClass("valError");
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el numero de documento" }] })
        $("#NUMERO_DOCUMENTO").focus();
    }
    if ($("#NOMBRE").val() == "") {
        flg = false;
        $("#NOMBRE").parents("span").addClass("valError");
        objData.push({ "NOMBRE": [{ ErrorMessage: "Debe ingresar el nombre" }] })
        $("#NOMBRE").focus();
    }
    if ($("#APELLIDO_PATERNO").val() == "") {
        flg = false;
        $("#APELLIDO_PATERNO").parents("span").addClass("valError");
        objData.push({ "APELLIDO_PATERNO": [{ ErrorMessage: "Debe ingresar el apellido paterno" }] })
        $("#APELLIDO_PATERNO").focus();
    }
    if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar un país" }] })
        $("#XPAIS").data("kendoComboBox").focus();
    }
    if ($("#XID_NACIONALIDAD").data("kendoComboBox").value() == null || $("#XID_NACIONALIDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_NACIONALIDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_NACIONALIDAD": [{ ErrorMessage: "Debe seleccionar una nacionalidad" }] })
        $("#XID_NACIONALIDAD").data("kendoComboBox").focus();
    }
    if ($("#FECHA_NACIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_NACIMIENTO").parents("span").addClass("valError");
        objData.push({ "FECHA_NACIMIENTO": [{ ErrorMessage: "Debe ingresar la fecha de nacimiento" }] })
        $("#FECHA_NACIMIENTO").focus();
    }
    if ($("#ID_TIPO_GENERO").data("kendoComboBox").value() == null || $("#ID_TIPO_GENERO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_GENERO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_GENERO": [{ ErrorMessage: "Debe seleccionar el genero" }] })
        $("#ID_TIPO_GENERO").data("kendoComboBox").focus();
    }
    if ($("#ID_TIPO_ESTADO_CIVIL").data("kendoComboBox").value() == null || $("#ID_TIPO_ESTADO_CIVIL").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_ESTADO_CIVIL_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_ESTADO_CIVIL": [{ ErrorMessage: "Debe seleccionar el estado civil" }] })
        $("#ID_TIPO_ESTADO_CIVIL").data("kendoComboBox").focus();
    }
    if ($("#DIRECCION").val() == "") {
        flg = false;
        $("#DIRECCION").parents("span").addClass("valError");
        objData.push({ "DIRECCION": [{ ErrorMessage: "Debe ingresar la dirección" }] })
        $("#DIRECCION").focus();
    }
    if ($("#NUM_CELULAR").val() == "") {
        flg = false;
        $("#NUM_CELULAR").parents("span").addClass("valError");
        objData.push({ "NUM_CELULAR": [{ ErrorMessage: "Debe ingresar telefono celular" }] })
        $("#NUM_CELULAR").focus();
    }
    else {
        if (!regex.test($("#NUM_CELULAR").val())) {
            flg = false;
            $("#NUM_CELULAR").parents("span").addClass("valError");
            objData.push({ "NUM_CELULAR": [{ ErrorMessage: "El número de celular solo puede contener números y un signo '+' opcional al principio" }] });
            $("#NUM_CELULAR").focus();
        }
    }
    if ($("#CORREO").val() == "") {
        flg = false;
        $("#CORREO").parents("span").addClass("valError");
        objData.push({ "CORREO": [{ ErrorMessage: "Debe ingresar el correo electronico" }] })
        $("#CORREO").focus();
    }
    if (flg) {
        $("#divErrorDatosResponsable").hide();
    }
    else {
        $("#divErrorDatosResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosResponsable"></ul>');
        errorAddJS("divErrorDatosResponsable", "ulListaErrorDatosResponsable", objData)
    }
    return flg;
}

function validInstitution() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XPERSONANATURAL").val().trim() == null || $("#XPERSONANATURAL").val().trim() == "") {
        if ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
            $("#ID_PERSONA_JURIDICA").data("kendoComboBox").focus();
        }
    }
    if ($("#ID_CARGO").data("kendoComboBox").value() == null || $("#ID_CARGO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_CARGO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_CARGO": [{ ErrorMessage: "Debe seleccionar el cargo" }] })
        $("#ID_CARGO").data("kendoComboBox").focus();
    }
    if (flg) {
        $("#divErrorInstitucion").hide();
    }
    else {
        $("#divErrorInstitucion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInstitucion"></ul>');
        errorAddJS("divErrorInstitucion", "ulListaErrorInstitucion", objData)
    }
    return flg;
}

function validUsuario() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var clave = $("#FLG_CLAVE").val();
    var user = $("#XUSUARIO").val();

    if (user == "") {
        if ($("#LOGIN").val() == "") {
            flg = false;
            $("#LOGIN").parents("span").addClass("valError");
            objData.push({ "LOGIN": [{ ErrorMessage: "Debe ingresar el login" }] })
            $("#LOGIN").focus();
        }
        if ($("#PASSWORD").val() == "") {
            flg = false;
            $("#PASSWORD").parents("span").addClass("valError");
            objData.push({ "PASSWORD": [{ ErrorMessage: "Debe ingresar el password" }] })
            $("#PASSWORD").focus();
        }
    }
    else {
        if (clave == '1') {
            if ($("#LOGIN").val() == "") {
                flg = false;
                $("#LOGIN").parents("span").addClass("valError");
                objData.push({ "LOGIN": [{ ErrorMessage: "Debe ingresar el login" }] })
                $("#LOGIN").focus();
            }
            if ($("#PASSWORD").val() == "") {
                flg = false;
                $("#PASSWORD").parents("span").addClass("valError");
                objData.push({ "PASSWORD": [{ ErrorMessage: "Debe ingresar el password" }] })
                $("#PASSWORD").focus();
            }
        }
        else {
            if ($("#LOGIN").val() == "") {
                flg = false;
                $("#LOGIN").parents("span").addClass("valError");
                objData.push({ "LOGIN": [{ ErrorMessage: "Debe ingresar el login" }] })
                $("#LOGIN").focus();
            }
        }
    }
    if (flg) {
        $("#divErrorUser").hide();
    }
    else {
        $("#divErrorUser").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUser"></ul>');
        errorAddJS("divErrorUser", "ulListaErrorUser", objData)
    }
    return flg;
}