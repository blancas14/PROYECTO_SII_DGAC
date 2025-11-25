$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridTipodocTramite();

        $("#btnBuscarTipodocTramite").click(function () {
            cargarGridTipodocTramite();

        });

        $("#btnLimpiarTipodocTramite").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridTipodocTramite();
        });

        $("#addNewTipodocTramite").click(function () {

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

        $("#addModifyTipodocTramite").click(function () {


            var dataDetalleTipodocTramite = $("#gridTipodoctramite").data("kendoGrid");
            var itemDataTipodocTramite = dataDetalleTipodocTramite.dataItem(dataDetalleTipodocTramite.select());
            if (itemDataTipodocTramite != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataTipodocTramite.XID_TIPO_DOC_TRAMITE;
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


    });
});

function cargarGridTipodocTramite() {

    $("#gridTipodoctramite").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Tipodoctramite/ListarTipoDocTramite",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TIPO_DOC_TRAMITE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_DOC_TRAMITE: { type: "string" },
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

    var grid = $("#gridTipodoctramite").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        height: 400,
        columns: [
            {
                field: "XID_TIPO_DOC_TRAMITE",
                title: "ID_TIPO_DOC_TRAMITE",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}