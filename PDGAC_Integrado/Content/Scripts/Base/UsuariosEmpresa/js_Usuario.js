$(document).ready(function () {

    $("#grid_usuario").css("width", "100%").DataTable({
        lengthMenu: [[10, 20, 100], ["10 en 10", "20 en 20", "100 en 100"]],
        filter: false,
        ordering: false,
        ajax: "/UsuariosEmpresa/GetUsuarios?" + "LOGIN=&ID_PERFIL=",
        "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
            if (aData.FLG_ESTADO == true) {
                $('.btnclassupdate', nRow).addClass('btntd');
            } 
        },
        columns: [
            { data: "LOGIN" },
            { data: "FULLNAME_PERSONA_NATURAL" },
            { data: "RAZON_SOCIAL" },
            {
                data: "FLAG_USUARIO_INTERNO", render: function (data, type, full, meta) {
                    return "<center>" + (data ? "Si" : "No") + "</center>";
                }
            },
            {
                data: "FLG_ESTADO", render: function (data, type, full, meta) {
                    return '<center><input class="check-box" disabled="disabled" type="checkbox" ' + (data ? "checked" : "") + '></center>';
                }
            },
            {
                /*data: "ID_USUARIO", render: function (data, type, full, meta) {
                    return '<button type="button" class="btn btn-default btn-xs modalMTC" data-url="/Usuario/EditUsuario?ID_USUARIO=' + data + '"><span class="glyphicon glyphicon-pencil"></span></button>';                    
                }*/
                data: "XUSUARIO", render: function (data, type, full, meta) {
                    return '<button type="button" class="btn btn-default btn-xs modalMTC" data-url="/UsuariosEmpresa/NewUsuario?Index=' + data + '"><span class="glyphicon glyphicon-pencil" data-toggle="tooltip" data-placement="bottom" title="Editar Usuario"></span></button>' +
                        '&nbsp;<button type="button" class="btn btn-default btn-xs modalMTC" data-url="/UsuariosEmpresa/GrupoUsuarios?Index=' + data + '"><span class="glyphicon glyphicon-user" data-toggle="tooltip" data-placement="bottom" title="Ver Grupo de Usuarios"></span></button>' +
                        '&nbsp;<button type="button" class="btn btn-default btn-xs btnclassupdate" onclick="actualizarusuario(\'' + data + '\')" ><span class="glyphicon glyphicon-calendar" data-toggle="tooltip" data-placement="bottom" title="Activar Usuario"></span></button>';
                    
                }
            }
        ]
    });

    $("#form_usuario").on("submit", function (e) {
        e.preventDefault();
        $("#grid_usuario").dataTable().fnReloadAjax("/UsuariosEmpresa/GetUsuarios?" + $(this).serialize());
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
            }
        }
    });



});

function ResetTextBox() {
    $("#ID_PERSONA_NATURAL").val(0);
    $("#FULLNAME_PERSONA_NATURAL").val("");
    $("#FULLNAME_PERSONA_NATURAL").prop("readonly", false);

}


function actualizarusuario(Index) {

    bootbox.confirm("¿Desea reactivar al usuario?", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/User/ActualizarCaducidad',
                type: 'POST',
                data: JSON.stringify({ Index: Index }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        $form = $("#form_usuario");
                        $form.submit();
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