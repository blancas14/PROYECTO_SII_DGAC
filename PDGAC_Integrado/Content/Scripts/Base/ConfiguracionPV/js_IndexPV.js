$(function () {

    buildGrid();

    $("#frmPlanVigilancia").submit(function (e) {
        e.preventDefault();
        buildGrid();
    });

    $("#grid").on("click", ".k-grid-Editar", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var dato = grid.dataItem($(e.currentTarget).closest("tr"));

        $.ajax({
            url: "/ConfiguracionPV/PlanVigilancia",
            data: {
                Index: dato.XID_CONTADOR_PLAN_VIGILANCIA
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
                url: "/ConfiguracionPV/AjaxSearchPV"
            },
            parameterMap: function (options, operation) {
                return {
                    NumPag: options.page, CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "DataPV",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_CONTADOR_PLAN_VIGILANCIA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ANIO: { type: "string" },
                    NUMERO: { type: "string" },
                    SIGLAS: { type: "string" },
                    ABREVIATURA_COORDINACION: { type: "string" },
                    DESC_CT: { type: "string" }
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
                field: "XID_CONTADOR_PLAN_VIGILANCIA",
                title: "XID_CONTADOR_PLAN_VIGILANCIA",
                hidden: true
            }, {
                field: "DESC_CT",
                title: "COORDINACIÓN TÉCNICA",
                flex: 1
            }, {
                field: "ANIO",
                title: "AÑO",
                width: 150
            }, {
                field: "NUMERO",
                title: "NÚMERO",
                width: 150
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                width: 150
            }, {
                field: "SIGLAS",
                title: "SIGLAS",
                width: 150
            }, {
                field: "ABREVIATURA_COORDINACION",
                title: "ABREVIATURA",
                width: 150
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-default btn-xs k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Modificar'><i class='fa fa-pencil'></i></a> ",
                width: 100
            }]
    });
}
