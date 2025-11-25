$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridInvestigador();

    $("#frmInvestigador").submit(function (e) {
        e.preventDefault();
        buildGridInvestigador();
    });

    $("#btnAddInvestigador").click(function () {
        $.ajax({
            url: "/Investigador/PartialViewInvestigador",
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

    $("#gridInvestigador").on("click", ".k-grid-EditInvestigador", function (e) {
        e.preventDefault();

        var grid = $("#gridInvestigador").data("kendoGrid");
        var oGenmInvestigadorCiaa = grid.dataItem($(e.currentTarget).closest("tr"));

        $.ajax({
            url: "/Investigador/PartialViewInvestigador",
            data: {
                XID_INVESTIGADOR_CIAA: oGenmInvestigadorCiaa.XID_INVESTIGADOR_CIAA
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


function buildGridInvestigador() {
    $("#gridInvestigador").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "GET",
                url: "/Investigador/AjaxSearchInvestigador"
            },
            parameterMap: function (options, operation) {
                return {
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "InvestigadoresCiaa",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_INVESTIGADOR_CIAA: { type: "string" },
                    XID_TRABAJADOR: { type: "string" },
                    CODIGO_TRABAJADOR: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DIRECCION_MTC: { type: "string" },
                    COORDINACION_TECNICA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 5,
        serverPaging: true
    });

    $("#gridInvestigador").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columns: [
            {
                field: "XID_INVESTIGADOR_CIAA",
                title: "XID_INVESTIGADOR_CIAA",
                hidden: true
            },
            {
                field: "XID_TRABAJADOR",
                title: "XID_TRABAJADOR",
                hidden: true
            },
            {
                field: "CODIGO_TRABAJADOR",
                title: "CODIGO",
                flex: 1,
                width: 80
            }, {
                field: "NOMBRE_COMPLETO",
                title: "NOMBRE COMPLETO",
                flex: 1
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "DIRECCION_MTC",
                title: "DIRECCION MTC",
                flex: 1
            }, {
                field: "COORDINACION_TECNICA",
                title: "COORDINACION TECNICA",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: '# if (FLG_ESTADO == true) {# <input type="checkbox" checked="checked" disabled="disabled"/> # } else {# <input type="checkbox" disabled="disabled"/> #} #',
                width: 80
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-primary k-grid-EditInvestigador' data-toggle='tooltip' data-placement='bottom' title='Editar Investigador'><i class='fa fa-pencil'></i></a>",
                width: 100
            }]
    });
}