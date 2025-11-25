$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $(".kDropDownList").css("width", "100%").kendoDropDownList();

    buildGridSucesoAereo();

    $("#frmSucesoAereo").submit(function (e) {
        e.preventDefault();
        buildGridSucesoAereo();
    });

    $("#btnRegistrar").click(function () {


        var dataDetalle = $("#gridSucesoAereo").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/BandejaCIAA/RegistrarUser';

            var url = urlx + '?Index=' + itemDatadetalle.XID_SUCESO_AEREO;



            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

});

function buildGridSucesoAereo() {
    $("#gridSucesoAereo").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/BandejaCIAA/AjaxSearchSucesoAereo"
            },
            parameterMap: function (options, operation) {
                return {
                    CODIGO_CIAA: $("#CODIGO_CIAA").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "SucesoAereos",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_SUCESO_AEREO: { type: "string" },
                    CODIGO_CIAA: { type: "string" },
                    MATRICULA: { type: "string" },
                    PROPIETARIO_AERONAVE: { type: "string" },
                    FABRICANTE: { type: "string" },
                    MODELO: { type: "string" },
                    FECHA_LOCAL: { type: "string" },
                    UBICACION: { type: "string" },
                    CLASIFICACION_SUCESO: { type: "string" },
                    FATALIDADES: { type: "string" },
                    ESTADO_SUCESO: { type: "string" },
                    FASE_VUELO_SUCESO: { type: "string" },
                    TIPO_OPERACION_SUCESO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridSucesoAereo").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_SUCESO_AEREO",
                title: "XID_SUCESO_AEREO",
                hidden: true
            }, {
                field: "CODIGO_CIAA",
                title: "CODIGO CIAA",
                //flex: 1
                width: 200
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                //flex: 1
                width: 100
            }, {
                field: "PROPIETARIO_AERONAVE",
                title: "COMPAÑIA",
                //flex: 1
                width: 500
            }, {
                field: "FABRICANTE",
                title: "FABRICANTE",
                //flex: 1
                width: 200
            }, {
                field: "MODELO",
                title: "MODELO",
                //flex: 1
                width: 200
            }, {
                field: "FECHA_LOCAL",
                title: "FECHA",
                //flex: 1
                width: 100
            }, {
                field: "UBICACION",
                title: "UBICACIÓN",
                //flex: 1
                width: 900
            }, {
                field: "CLASIFICACION_SUCESO",
                title: "CLASIFICACIÓN DEL SUCESO",
                //flex: 1
                width: 250
            }, {
                field: "FATALIDADES",
                title: "FATALIDADES",
                //flex: 1
                width: 150
            }, {
                field: "ESTADO_SUCESO",
                title: "ESTADO",
                //flex: 1
                width: 250
            }, {
                field: "FASE_VUELO_SUCESO",
                title: "FASE DE VUELO",
                //flex: 1
                width: 250
            }, {
                field: "TIPO_OPERACION_SUCESO",
                title: "TIPO DE OPERACIÓN",
                //flex: 1
                width: 350
            }]
    });
}
