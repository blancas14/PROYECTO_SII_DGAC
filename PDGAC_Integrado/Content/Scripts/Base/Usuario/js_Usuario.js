$(document).ready(function () {
    /*
    $("#grid_usuario").css("width", "100%").DataTable({
        lengthMenu: [[10, 20, 100], ["10 en 10", "20 en 20", "100 en 100"]],
        filter: false,
        ordering: false,
        ajax: "/Usuario/GetUsuarios?" + "LOGIN=&ID_PERFIL=",
        columns: [
            { data: "LOGIN" },
            { data: "FULLNAME_PERSONA_NATURAL" },
            { data: "DESCRIPCION_PERFIL" },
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
                
                data: "XUSUARIO", render: function (data, type, full, meta) {                    
                    return '<button type="button" class="btn btn-default btn-xs modalMTC" data-url="/Usuario/NewUsuario?Index=' + data + '"><span class="glyphicon glyphicon-pencil"></span></button>';
                }
            }
        ]
    });

    $("#form_usuario").on("submit", function (e) {
        e.preventDefault();
        $("#grid_usuario").dataTable().fnReloadAjax("/Usuario/GetUsuarios?" + $(this).serialize());
    });
    */

    $(window).load(function () {
        console.log('1');
        $("#ID_PERFIL").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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

        cargarGrid();

        $("#addBuscar").click(function () {

            cargarGrid();
        });
    });


});

function ResetTextBox() {
    $("#ID_PERSONA_NATURAL").val(0);
    $("#FULLNAME_PERSONA_NATURAL").val("");
    $("#FULLNAME_PERSONA_NATURAL").prop("readonly", false);

}

function cargarGrid() {

    $("#grid_usuario").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Usuario/GetUsuariosMain",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ LOGIN: $('#LOGIN').val(), ID_PERFIL: $('#ID_PERFIL').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "Usuarios",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XUSUARIO: { type: "string" },
                    LOGIN: { type: "string" },
                    FULLNAME_PERSONA_NATURAL: { type: "string" },
                    DESCRIPCION_PERFIL: { type: "string" },
                    FLAG_USUARIO_INTERNO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid_usuario").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "single",
        //height: 400,
        columns: [
            {
                field: "XUSUARIO",
                title: "<div align=center>XUSUARIO</div>",
                hidden: true
            }, {
                field: "LOGIN",
                title: "<div align=center>Usuario</div>",
                width: 150
            }, {
                field: "FULLNAME_PERSONA_NATURAL",
                title: "<div align=center>Nombre Completo</div>",
                flex: 1
            }, {
                field: "DESCRIPCION_PERFIL",
                title: "<div align=center>Perfil</div>",
                width: 250
            }, {
                field: "FLAG_USUARIO_INTERNO",
                title: "<div align=center>¿Usuario interno?</div>",
                template: "# if (FLAG_USUARIO_INTERNO == true) {# SI # } else {# NO #} #",
                width: 150
            }, {
                field: "FLG_ESTADO",
                title: "<div align=center>Activo</div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 70
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' class='btn btn-default btn-xs modalMTC' data-url='/Usuario/NewUsuario?Index=#: XUSUARIO #'><span class='glyphicon glyphicon-pencil'></span></button> ",
                width: 120
            }]
    }).data("kendoGrid");

}