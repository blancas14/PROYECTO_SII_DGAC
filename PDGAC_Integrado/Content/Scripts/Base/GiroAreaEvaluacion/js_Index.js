$(document).ready(function () {
    $(window).load(function () {

        $("#XID_GIRO").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        var _xgiro = $.trim($("#XID_GIRO").data("kendoComboBox").value());
        cargaGiroAreaEvaluacion(_xgiro);

        $("#btnBuscarAreaEvaluacion").click(function () {
            var _xgiro = $.trim($("#XID_GIRO").data("kendoComboBox").value());
            cargaGiroAreaEvaluacion(_xgiro);
        });

        $("#btnLimpiarAreaEvaluacion").click(function () {
            $("#XID_GIRO").data("kendoComboBox").value('')
            cargaGiroAreaEvaluacion('');
        });



        $("#addNewGiroAreaEvaluacion").click(function () {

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

        $("#addModifyGiroAreaEvaluacion").click(function () {


            var dataDetalleArea = $("#gridGiroAreaEvaluacion").data("kendoGrid");
            var itemDataArea = dataDetalleArea.dataItem(dataDetalleArea.select());
            if (itemDataArea != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataArea.XID_GIRO_AREA_EVALUACION;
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
                bootbox.alert("Seleccione un registro de la tabla");
            }


        });


        $("#BTNItemsGiroAreaEvaluacion").click(function () {


            var dataDetalleArea = $("#gridGiroAreaEvaluacion").data("kendoGrid");
            var itemDataArea = dataDetalleArea.dataItem(dataDetalleArea.select());
            if (itemDataArea != undefined) {

                var url = $(this).attr('data-url') + '?xid_GiroAreaEval=' + itemDataArea.XID_GIRO_AREA_EVALUACION;
                $(location).attr("href", url);

            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }


        });


    });
});

function cargaGiroAreaEvaluacion() {

    $("#gridGiroAreaEvaluacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/GiroAreaEvaluacion/ListarGiroAreEvaluacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    XID_GIRO: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                    , page: options.page
                    , pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_GIRO_AREA_EVALUACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_GIRO_AREA_EVALUACION: { type: "string" },
                    XID_GIRO: { type: "string" },
                    DESC_GIRO: { type: "string" },
                    XID_AREA_EVALUACION: { type: "string" },
                    DESC_AREA_EVALUACION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridGiroAreaEvaluacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_GIRO_AREA_EVALUACION",
                title: "ID_GIRO_AREA_EVALUACION",
                hidden: true
            }, {
                field: "XID_GIRO",
                title: "XID_GIRO",
                hidden: true
            }, {
                field: "DESC_GIRO",
                title: "GIRO",
                width: 350
            }, {
                field: "XID_AREA_EVALUACION",
                title: "XID_AREA_EVALUACION",
                hidden: true
            }, {
                field: "DESC_AREA_EVALUACION",
                title: "AREA DE EVALUACION",
                width: 250
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}