$(document).ready(function () {
    cargarGridPagoCoactivo();
});

$(function () {
    
    
    $("#btnRegistrarPagos").click(function () {
        //        console.log($("#XID_DETALLE_INFRACCION_DIS").val());

        var url = $(this).attr('data-url') + '?xid_detalle_infrac=' + $("#XID_DETALLE_INFRACCION_DIS").val();
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal3";
        var seccionContenedor = ".contenedor3";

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



});


function cargarGridPagoCoactivo() {
    $("#gridPagosCoactivo").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandejaInfraccion/ListarPagosCoactivo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_detalle_infrac: $('#XID_DETALLE_INFRACCION_DIS').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_PAGOS_INFRACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DETALLE_INFRACCION: { type: "string" },
                    XID_PAGO_INFRACCION: { type: "string" },
                    DESC_DOCPAGO: { type: "string" },
                    STR_MONTO: { type: "string" },
                    STRFEC_PAGO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridPagosCoactivo").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                title: "XID_DETALLE_INFRACCION",
                field: "XID_DETALLE_INFRACCION",
                hidden: true
            }, {
                title: "XID_PAGO_INFRACCION",
                field: "XID_PAGO_INFRACCION",
                hidden: true
            }, {
                title: "<div align='center'>DOCUMENTO</div>",
                field: "DESC_DOCPAGO",
                width: 150,
                template: '<span style="text-align:center">#= DESC_DOCPAGO #</span>'

            }, {
                title: "<div align='center'>MONTO S/.</div>",
                field: "STR_MONTO",
                width: 100,
                template: '<span style="float:right">#= STR_MONTO #</span>'
            }, {
                title: "<div align='center'>FECHA DE PAGO</div>",
                field: "STRFEC_PAGO",
                width: 100,
                template: '<span style="text-align:center">#= STRFEC_PAGO #</span>'
            }, /*{
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            },*/ {
                width: 70,
                template: "<div align='center'> # if (FLG_ESTADO == true) {#  <a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Editar Pago' onclick='EditPago();'><span class='glyphicon glyphicon-pencil'></span></a>&nbsp;&nbsp;<a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Pago' onclick='RemovePago();'><span class='glyphicon glyphicon-remove'></span></a>#}#</div>"
            }]
    }).data("kendoGrid");


}


function EditPago() {
    var dataDetallePagos = $("#gridPagosCoactivo").data("kendoGrid");
    var itemDataPagos = dataDetallePagos.dataItem(dataDetallePagos.select());

    if (itemDataPagos != undefined) {

        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal3";
        var seccionContenedor = ".contenedor3";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: 'RegistraPagoCoactivo',
            data: {
                xid_detalle_infrac: itemDataPagos.XID_DETALLE_INFRACCION
                , xid_detalle_pago: itemDataPagos.XID_PAGO_INFRACCION
            },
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

}

function RemovePago() {
    var dataDetallePagos = $("#gridPagosCoactivo").data("kendoGrid");
    var itemDataPagos = dataDetallePagos.dataItem(dataDetallePagos.select());

    if (itemDataPagos != undefined) {

        bootbox.confirm("¿Estas seguro de eliminar el pago?", function (result) {
            if (result) {

                $.ajax({
                    url: 'EliminarPago',
                    data: {
                        xid_detalle_infrac: itemDataPagos.XID_DETALLE_INFRACCION
                        , xid_detalle_pago: itemDataPagos.XID_PAGO_INFRACCION
                    },
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        desbloqObject();
                        console.log(data);
                        if (!data.rpta) {
                            bootbox.alert(data.errores);
                        } else {
                            bootbox.alert(data.errores);
                            cargarGridPagoCoactivo();

                        }
                    }
                });

            }
        });

    }
}