$(function () {
    
    buildGrid();

    $("#frmInicioPV").submit(function (e) {
        e.preventDefault();
        buildGrid();
    });
    
    $("#grid").on("click", ".k-grid-Editar", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var dato = grid.dataItem($(e.currentTarget).closest("tr"));

        $.ajax({
            url: "/ConfiguracionPV/ListaVerificacion",
            data: {
                Index: dato.XID_INICIO_LV
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(".seccionModal").html(data);
                $(".contenedor").modal("show");
            }
        });
    });

});

function buildGrid() {
    $("#grid").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/ConfiguracionPV/AjaxSearch"
            },
            parameterMap: function (options, operation) {
                return {
                    NumPag: options.page, CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "DataLV",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_INICIO_LV: { type: "string" },
                    DESC_CT: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    DESC_MES: { type: "string" },
                    DESC_DIA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 20,
        serverPaging: true
    });

    $("#grid").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columns: [
            {
                field: "XID_INICIO_LV",
                title: "XID_INICIO_LV",
                hidden: true
            }, {
                field: "DESC_CT",
                title: "COORDINACIÓN TÉCNICA",
                flex: 1
            }, {
                field: "DESC_ANIO",
                title: "AÑO",
                width: 150
            }, {
                field: "DESC_MES",
                title: "MES",
                width: 150
            }, {
                field: "DESC_DIA",
                title: "DÍA",
                width: 150
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-default btn-xs k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Modificar'><i class='fa fa-pencil'></i></a> ",
                width: 100
            }]
    });
}
