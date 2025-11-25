$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_MARCA_RPAS").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_MARCA_RPAS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_PAIS").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PAIS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TIPO_MOTOR_RPAS").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_MOTOR_RPAS",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildGridModeloRpas();

    $("#frmSearchModeloRpas").submit(function (e) {
        e.preventDefault();
        buildGridModeloRpas();
    });

    $("#frmSearchModeloRpas").on("reset", function (e) {
        e.preventDefault();
        $("#DESCRIPCION").val("");
        $("#XID_MARCA_RPAS").data("kendoComboBox").value("");
        $("#XID_PAIS").data("kendoComboBox").value("");
        $("#XID_TIPO_MOTOR_RPAS").data("kendoComboBox").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridModeloRpas();
    });
});

function buildGridModeloRpas() {
    $("#gridModeloRpas").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/ModeloRpas/AjaxSearchModeloRpas"
            },
            parameterMap: function (options, operation) {
                return {
                    DESCRIPCION: $("#DESCRIPCION").val(),
                    XID_MARCA_RPAS: $("#XID_MARCA_RPAS").val(),
                    XID_PAIS: $("#XID_PAIS").val(),
                    XID_TIPO_MOTOR_RPAS: $("#XID_TIPO_MOTOR_RPAS").val(),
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
                    XID_MODELO_RPAS: { type: "string" },
                    XID_MODELO_RPAS: { type: "string" },
                    XID_PAIS: { type: "string" },
                    XID_TIPO_MOTOR_RPAS: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    CANT_MOTOR: { type: "number" },
                    FRECUENCIA: { type: "string" },
                    PESO_MAX_DESPEGUE: { type: "string" },
                    MIN_AUTONOMIA: { type: "number" },
                    DESC_MODELO_RPAS: { type: "string" },
                    DESC_PAIS: { type: "string" },
                    DESC_TIPO_MOTOR_RPAS: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridModeloRpas").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_MODELO_RPAS",
                title: "XID_MODELO_RPAS",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "MODELO",
                width: 100
            }, {

                field: "DESC_MARCA_RPAS",
                title: "MARCA",
                width: 100
            }, {

                field: "DESC_PAIS",
                title: "PAÍS",
                width: 100
            }, {

                field: "DESC_TIPO_MOTOR_RPAS",
                title: "TIPO MOTOR",
                width: 50
            }, {

                field: "CANT_MOTOR",
                title: "CANT. MOTOR",
                width: 50
            }, {

                field: "FRECUENCIA",
                title: "FRECUENCIA",
                width: 50
            }, {

                field: "PESO_MAX_DESPEGUE",
                title: "PESO MAX. DESPEGUE",
                width: 50
            }, {

                field: "MIN_AUTONOMIA",
                title: "MIN. AUTONOMIA",
                width: 50
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 50
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/ModeloRpas/ModeloRpas?XID_MODELO_RPAS=#=XID_MODELO_RPAS#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TIPO MOTOR'><i class='fa fa-pencil'></i></button> ",
                width: 50
            }]
    });
}
