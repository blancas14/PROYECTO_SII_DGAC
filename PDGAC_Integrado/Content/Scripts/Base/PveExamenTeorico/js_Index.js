$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#APE_NOMBRES").css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        template: "<div>#=NOMBRE_COMPLETO#<br/>#=DESC_TIPO_DOCUMENTO#: #=NUMERO_DOCUMENTO#</div>",
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PveExamenTeorico/AjaxSelectUsuarioPve",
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

    $("#XID_CATEGORIA_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_ESTADO_EXAMEN_PVE").css("width", "100%").kendoDropDownList();

    buildGridExamenTeoricoPve();

    $("#frmSearchExamenTeoricoPve").submit(function (e) {
        e.preventDefault();
        buildGridExamenTeoricoPve();
    });

    $("#frmSearchExamenTeoricoPve").on("reset", function (e) {
        e.preventDefault();
        $("#APE_NOMBRES").data("kendoAutoComplete").value("");
        $("#XID_CATEGORIA_PVE").data("kendoComboBox").value("");
        $("#XID_ESTADO_EXAMEN_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        $("#XID_USUARIO_PVE").val("");
        buildGridExamenTeoricoPve();
    });
});

function buildGridExamenTeoricoPve() {
    $("#gridExamenTeoricoPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveExamenTeorico/AjaxSearchExamenTeoricoPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
                    XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE").val(),
                    XID_ESTADO_EXAMEN_PVE: $("#XID_ESTADO_EXAMEN_PVE").val(),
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
                    XID_EXAMEN_TEORICO_PVE: { type: "string" },
                    XID_PERSONA_NATURAL_PVE: { type: "string" },
                    XID_CATEGORIA_PVE: { type: "string" },
                    XID_ESTADO_EXAMEN_PVE: { type: "string" },
                    COD_EXAMEN_TEORICO: { type: "string" },
                    APE_NOMBRES: { type: "string" },
                    XFECHA_INICIO_PROGRAMADO: { type: "string" },
                    XFECHA_HORA_INICIAL: { type: "string" },
                    XFECHA_HORA_FINAL: { type: "string" },
                    NOTA: { type: "number" },
                    NRO_EXAMEN_CATEGORIA: { type: "number" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_EVALUADOR: { type: "string" },
                    DESC_ESTADO_EXAMEN: { type: "string" },
                    COD_CATEGORIA: { type: "string" },
                    DESC_CATEGORIA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    FLG_HISTORICO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridExamenTeoricoPve").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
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

                field: "APE_NOMBRES",
                title: "ADMINISTRADO",
                width: 150
            }, {

                field: "DESC_CATEGORIA",
                title: "EXAMEN",
                template: kendo.template($("#template").html()),
                width: 250
            }, {

                field: "NRO_EXAMEN_CATEGORIA",
                title: "NRO DE VECES",
                template: "<div class='text-center'>#=NRO_EXAMEN_CATEGORIA#</div>",
                width: 60
            }, {

                field: "DESC_EVALUADOR",
                title: "EVALUADOR",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: kendo.template($("#accionesTemplate").html()),
                width: 150
            }]
    });
}
