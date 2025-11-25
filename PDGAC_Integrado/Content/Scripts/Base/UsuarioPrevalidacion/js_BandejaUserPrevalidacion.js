$(document).ready(function () {

    $("#grid_usuario").css("width", "100%").DataTable({
        lengthMenu: [[10, 20, 100], ["10 en 10", "20 en 20", "100 en 100"]],
        filter: false,
        ordering: false,
        ajax: "/UsuarioPrevalidacion/GetUsuariosPrevalidacion?" + "LOGIN=&XPERSONAJURIDICA=",
        columns: [
            { data: "LOGIN" },
            { data: "FULLNAME_PERSONA_NATURAL" },
            { data: "RAZON_SOCIAL" },
            { data: "CODIGO_OACI", width: "50px" },
            { data: "DESCRIPCION_PERFIL" },
            {
                data: "FLG_ESTADO", width: "60px", render: function (data, type, full, meta) {
                    return '<center><input class="check-box" disabled="disabled" type="checkbox" ' + (data ? "checked" : "") + '></center>';
                }
            },
            {
                data: "FLAG_USUARIO_INTERNO", width: "60px", render: function (data, type, full, meta) {
                    return '<center><input class="check-box" disabled="disabled" type="checkbox" ' + (data ? "checked" : "") + '></center>';
                }
            },
            {
                width: "70px", 'mRender': function (data, type, full) {
                    return '<button type="button" class="btn btn-default btn-xs" onclick="actualizarusuario(\'' + full.XID_PERSONA_NATURAL + '^' + full.ID_PERSONA_JURIDICA + '\')" ><span class="glyphicon glyphicon-pencil" data-toggle="tooltip" data-placement="bottom" title="Editar Persona"></span></button>' +
                        '&nbsp;<button type="button" class="btn btn-primary btn-xs modalMTC" data-url="/UsuarioPrevalidacion/NewUsuario?Index=' + full.XUSUARIO + '^' + full.ID_PERSONA_JURIDICA + '^' + full.ID_PERSONA_NATURAL + '"><span class="glyphicon glyphicon-user" data-toggle="tooltip" data-placement="bottom" title="Registrar Usuario"></span></button>' +
                        '&nbsp;<button type="button" class="btn btn-success btn-xs" onclick="asignarperfil(\'' + full.XUSUARIO + '^' + full.ID_PERSONA_NATURAL + '\')" ><span class="glyphicon glyphicon-pencil" data-toggle="tooltip" data-placement="bottom" title="Asignar Perfil"></span></button>';
                }
            }
        ]
    });

    $("#form_usuario").on("submit", function (e) {
        e.preventDefault();
        $("#grid_usuario").dataTable().fnReloadAjax("/UsuarioPrevalidacion/GetUsuariosPrevalidacion?" + $(this).serialize());
    });

    $("#XPERSONAJURIDICA").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                $form = $("#form_usuario");
                $form.submit();
            }
        }
    });

    $("#btnNuevoUsuario").bind("click", function () {
        var urlx = '/UsuarioPrevalidacion/IndexPrevalidacion';
        window.location = urlx;
    });

    $("#btnLimpiar").click(function () {
        $('#LOGIN').val('')
        $('#XPERSONAJURIDICA').data("kendoComboBox").value('');
        $("#grid_usuario").dataTable().fnReloadAjax("/UsuarioPrevalidacion/GetUsuariosPrevalidacion?" + $(this).serialize());
    });
});

function ResetTextBox() {
    $("#ID_PERSONA_NATURAL").val(0);
    $("#FULLNAME_PERSONA_NATURAL").val("");
    $("#FULLNAME_PERSONA_NATURAL").prop("readonly", false);
}

function actualizarusuario(Index) {
    var urlx = '/UsuarioPrevalidacion/IndexPrevalidacion';
    var url = urlx + '?Index=' + Index;
    window.location = url;
}

function registrarlogin(Index) {
    var urlx = '/UsuarioPrevalidacion/IndexPrevalidacion';
    var url = urlx + '?Index=' + Index;
    window.location = url;
}

function asignarperfil(Index) {
    bootbox.confirm("¿Esta seguro de asignarle el perfil?", function (result) {
        if (result) {

            var T_GENM_USUARIO = {
                XUSUARIO: Index,
                ID_PERFIL: $("#ID_PERFIL").val()
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/UsuarioPrevalidacion/SavePerfil',
                type: 'POST',
                data: JSON.stringify({
                    objUsuario: T_GENM_USUARIO
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorx", "ulListaErrorx", data.errores);
                    }
                    else {
                        $("#grid_usuario").dataTable().fnReloadAjax("/UsuarioPrevalidacion/GetUsuariosPrevalidacion?" + $(this).serialize());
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
}