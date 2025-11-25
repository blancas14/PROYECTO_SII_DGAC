$(document).ready(function () {

    $("#grid_grupo").css("width", "100%").DataTable({
        lengthMenu: [[5, 10, 20], ["5 en 5", "10 en 10", "20 en 20"]],
        filter: false,
        ordering: false,        
        ajax: "/UsuariosEmpresa/GetGrupoUsuarios?" + "LOGIN=" + $("#XID_USUARIO_GRUPO").val(),
        "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
            console.log(aData);
            if (aData.ID_PERFIL == "2083") {
                $('td', nRow).css('background-color', '#428bca');
            }
        },
        columns: [
            { data: "LOGIN" },
            { data: "FULLNAME_PERSONA_NATURAL" },
            { data: "DESCRIPCION_PERFIL" },
            {
                data: "FLG_ESTADO", render: function (data, type, full, meta) {
                    return '<center><input class="check-box" disabled="disabled" type="checkbox" ' + (data ? "checked" : "") + '></center>';
                }
            }
        ]
    });

});