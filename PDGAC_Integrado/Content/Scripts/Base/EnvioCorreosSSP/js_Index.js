$(document).ready(function () {
    

    cargarGrid();

    $("#btnNuevoProceso").click(function () {

        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";
        console.log(url);
        console.log(seccionContenedor);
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

    $("#btnBuscar").click(function () {

        cargarGrid();
    });

    $("#grid").on("click", ".k-grid-EditarProceso", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        //console.log(dataItem.XID_TRABAJADOR);


        var url = "/EnvioCorreosSSP/NuevoProceso?Id_Proceso=" + dataItem.XID_PROCESO_DGAC;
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
    
    $("#grid").on("click", ".k-grid-Correo", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        //console.log(dataItem.XID_TRABAJADOR);


        var url = "/EnvioCorreosSSP/ProgramarCorreo?Index=" + dataItem.XID_PROCESO_DGAC;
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
    

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EnvioCorreosSSP/ListaProceso",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    In_Descripcion: $('#txtDescripcion').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CORREO_PROCESO_DGAC: { type: "string" },
                    CODIGO: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_CORREO_PROCESO_DGAC",
                title: "XID_CORREO_PROCESO_DGAC",
                hidden: true
            }, {
                field: "CODIGO",
                title: "CODIGO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 100
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EditarProceso' data-toggle='tooltip' data-placement='bottom' title='Editar Proceso'><span class='glyphicon glyphicon-pencil'></span></a>&nbsp;" +
                            "<a class='btn btn-info btn-xs k-grid-Correo' data-toggle='tooltip' data-placement='bottom' title='Programar Correo'><span class='glyphicon glyphicon-envelope'></span></a>" +
                            "</div>",
                width: 90
            }]
    }).data("kendoGrid");

}

