$(document).ready(function () {

    cargarUsuarioIDE();

    $('#FULLNAME_PERSONA_NATURAL').keypress(function (e) {

        if ($.trim($(this).val()).length > 0) {

            cargarUsuarioIDE();

        } else {
            cargarUsuarioIDE();
        }
    });


    $("#addNewUsuario").click(function () {

        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });

    $("#gridUsuarioIDE").on("click", ".k-grid-RegistrarUsuario", function (e) {
        e.preventDefault();
        var grid = $("#gridUsuarioIDE").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        //console.log(dataItem.XID_TRABAJADOR);


        var url = "/RegistrarIDE/Usuario?Index=" + dataItem.XID_PERSONA_NATURAL + "&Index2=" + dataItem.XID_BANDEJA_IDE;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });

    $("#gridUsuarioIDE").on("click", ".k-grid-ProgramarUsuario", function (e) {
        e.preventDefault();
        var grid = $("#gridUsuarioIDE").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        //console.log(dataItem.XID_TRABAJADOR);


        var url = "/RegistrarIDE/ProgramarIDE?Index=" + dataItem.XID_PERSONA_NATURAL;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });

    $("#addEditUsuario").click(function () {
        var dataPersona = $("#gridUsuarioIDE").data("kendoGrid");
        var itemDataPersona = dataPersona.dataItem(dataPersona.select());

        if (itemDataPersona != undefined) {

            var url = '/RegistrarIDE/Index' + '?Index=' + itemDataPersona.XID_PERSONA_NATURAL;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione solo una persona");
        }


    });

    $("#btnReporteUser").click(function (e) {
        e.preventDefault();
        descargarUser();
    });

});

function cargarUsuarioIDE() {

    $("#gridUsuarioIDE").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/RegistrarIDE/ListarPersonaIDE",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    nombre_completo: $('#FULLNAME_PERSONA_NATURAL').val(),
                    //tipo_contrato: $.trim($("#xtipoContrato").data("kendoMultiSelect").value().join()),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_T_GENM_BANDEJA_IDE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_BANDEJA_IDE: { type: "string" },
                    XID_PERSONA_NATURAL: { type: "string" },
                    FULLNAME_PERSONA_NATURAL: { type: "string" },
                    TIPO_DOCUMENTO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridUsuarioIDE").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_BANDEJA_IDE",
                title: "XID_BANDEJA_IDE",
                hidden: true
            }, {
                field: "XID_PERSONA_NATURAL",
                title: "XID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "FULLNAME_PERSONA_NATURAL",
                title: "<div align='center'>NOMBRE</div>",
                width: 220
            }, {
                field: "TIPO_DOCUMENTO",
                title: "<div align='center'>DOCUMENTO</div>",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Registrado</span> # } else {# <span class='badge badge-light'>Deshabilitado</span> #} #",
                width: 100
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-RegistrarUsuario' data-toggle='tooltip' data-placement='bottom' title='Registrar Usuario'><span class='fa fa-search'>&nbsp;<span class='fa fa-pencil'></span></a> " +
                            //"<a class='btn btn-primary btn-xs k-grid-ProgramarUsuario' data-toggle='tooltip' data-placement='bottom' title='Programar IDE'><span class='fa fa-calendar'></span></a> " +
                            "</div>",
                width: 100
            }]
    }).data("kendoGrid");

}

function descargarUser() {

    var strRuta = "/RegistrarIDE/ReporteUserIDE"
    
    window.open(strRuta);
}