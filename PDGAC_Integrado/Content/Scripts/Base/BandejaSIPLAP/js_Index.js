$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridBandejaSIPLAP();

    $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoDropDownList();

    $("#frmSearchBandejaSIPLAP").submit(function (e) {
        e.preventDefault();
        buildGridBandejaSIPLAP();
    });

    $("#frmSearchBandejaSIPLAP").on("reset", function (e) {
        e.preventDefault();
        $("#ID_TIPO_DOCUMENTO").data("kendoDropDownList").value("");
        $("#NUMERO_DOCUMENTO").val("");
        $("#NOMBRE_COMPLETO").val("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridBandejaSIPLAP();
    });
});

function buildGridBandejaSIPLAP() {
    $("#gridBandejaSIPLAP").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/BandejaSIPLAP/AjaxSearchSIPLAP"
            },
            parameterMap: function (options, operation) {
                return {
                    ID_TIPO_DOCUMENTO: $("#ID_TIPO_DOCUMENTO").val(),
                    NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_SIPLAP: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    ID_TIPO_DOCUMENTO: { type: "number" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 20,
        serverPaging: true
    });

    $("#gridBandejaSIPLAP").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_SIPLAP",
                title: "XID_SIPLAP",
                hidden: true
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                width: 100
            }, {

                field: "NUMERO_DOCUMENTO",
                title: "Nº DOCUMENTO",
                width: 100
            }, {
                field: "NOMBRE_COMPLETO",
                title: "PERSONAL AERONAUTICO",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/BandejaSIPLAP/SIPLAP?XID_SIPLAP=#=XID_SIPLAP#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR SIPLAP'><i class='fa fa-pencil'></i></button> ",
                width: 100
            }]   
    });
}
