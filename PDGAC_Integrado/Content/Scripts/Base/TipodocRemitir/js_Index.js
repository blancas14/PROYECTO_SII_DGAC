$(document).ready(function () {
    $(window).load(function () {

        $('#descripcion').keypress(function (e) {
            if (e.keyCode == 13) {
                cargarGridTipoAdjunto();
            }
        });

        $("#descripcion").focus();

        cargarGridTipoAdjunto();

        $("#btnBuscarTipoAdjunto").click(function () {
            cargarGridTipoAdjunto();

        });

        $("#btnLimpiarTipoAdjunto").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridTipoAdjunto();
        });



        $("#addNewTipoAdjuntoAut").click(function () {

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

        $("#addModifyTipoAdjuntoAut").click(function () {


            var dataDetalleColorOjo = $("#gridTIpoAdjunto").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XID_TIPO_ADJUNTO_AUT;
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

function cargarGridTipoAdjunto() {

    $("#gridTIpoAdjunto").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TIpodocRemitir/ListarTipoDocRemitir",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TIPO_ADJUNTO_AUT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_ADJUNTO_AUT: { type: "string" },
                    DESC_ADJUNTO_ESP: { type: "string" },
                    DESC_ADJUNTO_ENG: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    FLG_ACTIVO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTIpoAdjunto").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",

        columns: [
            {
                field: "XID_TIPO_ADJUNTO_AUT",
                title: "ID_TIPO_ADJUNTO_AUT",
                hidden: true
            }, {
                field: "DESC_ADJUNTO_ESP",
                title: "DESCRIPCIÓN <br> ESPAÑOL",
                width: 250
            }, {
                field: "DESC_ADJUNTO_ENG",
                title: "DESCRIPCIÓN <br> INGLES",
                width: 250
            }/*, {
                field: "FLG_ACTIVO",
                title: "ESTADO",
                template: "# if (FLG_ACTIVO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 150
            }*/]
    }).data("kendoGrid");

}