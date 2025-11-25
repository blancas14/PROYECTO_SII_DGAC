$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#APE_NOMBRES").css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PvePrepararExamen/AjaxSelectUsuarioPve",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();

            $("#XID_USUARIO_PVE").val("");

            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_USUARIO_PVE").val(item.XID_USUARIO_PVE);
                }
            });

            !$("#XID_USUARIO_PVE").val() && this.value("");
        }
    });

    buildGridPrepararExamen();

    $("#gridPrepararExamen").on("click", ".print", function (e) {
        e.preventDefault();

        var dataItem = $("#gridPrepararExamen")
            .data("kendoGrid")
            .dataItem($(e.currentTarget).closest("tr"));
        
        var objData = {
            XID_EXAMEN_TEORICO_PVE: dataItem.XID_EXAMEN_TEORICO_PVE,
            RESPUESTA: $("#RESPUESTA").val()
        };

        $.ajax({
            type: "GET",
            dataType: "html",
            url: "/PvePrepararExamen/EmitirReporteExamen",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $(".seccionModal").html(data);
                $(".contenedor").modal('show');
                desbloqObject();
            }
        });
    });

    $("#frmSearchPrepararExamen").submit(function (e) {
        e.preventDefault();
        buildGridPrepararExamen();
    });

    $("#frmSearchPrepararExamen").on("reset", function (e) {
        e.preventDefault();
        $("#APE_NOMBRES").data("kendoAutoComplete").value("");
        $("#XID_USUARIO_PVE").val("");
        $("#NUMERO_DOCUMENTO").val("");
        buildGridPrepararExamen();
    });
});

function buildGridPrepararExamen() {
    $("#gridPrepararExamen").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PvePrepararExamen/AjaxSearchPrepararExamen"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
                    NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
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
                    XID_EXAMEN_TEORICO_PVE: { type: "string" },
                    XID_USUARIO_PVE: { type: "string" },
                    XID_CATEGORIA_PVE: { type: "string" },
                    COD_EXAMEN_TEORICO: { type: "string" },
                    XFECHA_EVALUACION: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    APE_NOMBRES: { type: "string" },
                    COD_CATEGORIA: { type: "string" },
                    DESC_CATEGORIA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridPrepararExamen").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        toolbar: kendo.template($("#toolbarTemplate").html()),
        columns: [
            {
                field: "XID_EXAMEN_TEORICO_PVE",
                title: "XID_EXAMEN_TEORICO_PVE",
                hidden: true
            }, {
                field: "COD_EXAMEN_TEORICO",
                title: "COD. EXAMEN",
                width: 100
            }, {
                field: "COD_CATEGORIA",
                title: "CÓDIGO",
                width: 100
            }, {

                field: "DESC_CATEGORIA",
                title: "CATEGORIA",
                width: 250
            }, {

                field: "XFECHA_EVALUACION",
                title: "FEC. EVALUACIÓN",
                width: 100
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' class='btn btn-primary btn-sm print' data-toggle='tooltip' data-placement='bottom' title='VER REPORTE'><i class='fa fa-print'></i></button> ",
                width: 80
            }]
    });

    $("#gridPrepararExamen").find("#RESPUESTA").kendoDropDownList();
}
