$(document).ready(function () {

    $("#btnDisposicion").attr('disabled', 'disabled');
    cargarGridRuta();


    $("#btnAdjuntar").click(function () {

        var dataDetalleRuta = $("#gridRuta").data("kendoGrid");
        var itemDataRuta = dataDetalleRuta.dataItem(dataDetalleRuta.select());

        if (itemDataRuta != undefined) {
            var flg_paso = itemDataRuta.FLG_ARCHIVAR;
            if (flg_paso == '1') {

                var url = $(this).attr('data-url') + '?xid_detalle_infrac=' + itemDataRuta.XID_DETALLE_INFRACCION + '&xid_infrac=' + itemDataRuta.XID_INFRACCION;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');

                var seccionModal = ".seccionModal2";
                var seccionContenedor = ".contenedor2";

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
                bootbox.alert("Este paso no esta habilitado para adjuntar archivos");
            }
        }
        else {
            bootbox.alert("Debe seleccionar un paso");
        }
    });

    $("#btnDatosComplementarios").click(function () {

        var dataDetalleRuta = $("#gridRuta").data("kendoGrid");
        var itemDataRuta = dataDetalleRuta.dataItem(dataDetalleRuta.select());

        if (itemDataRuta != undefined) {

                var url = $(this).attr('data-url') + '?xid_detalle_infrac=' + itemDataRuta.XID_DETALLE_INFRACCION + '&xid_infrac=' + itemDataRuta.XID_INFRACCION;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');

                var seccionModal = ".seccionModal2";
                var seccionContenedor = ".contenedor2";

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
            bootbox.alert("Debe seleccionar un paso");
        }
    });

    $("#btnDisposicion").click(function () {

        var dataDetalleRuta = $("#gridRuta").data("kendoGrid");
        var itemDataRuta = dataDetalleRuta.dataItem(dataDetalleRuta.select());

        if (itemDataRuta != undefined) {

            $.ajax({
                url: 'EvaluaDisposicion',
                data: { xid_unidad_organica: itemDataRuta.XID_RUTA_INFRACCION, xid_unidad_accion: itemDataRuta.XID_ESTADO_INFRACCION },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    //console.log(data);
                    var array = data.split("*");
                    if (array[0].length == 0) {
                        bootbox.alert("Este paso no esta habilitado para adicionar una disposicion / sancion");
                    }
                    else {
                       
                        var divModal = $(this).attr('data-div');
                        var divContenedor = $(this).attr('data-contenedor');

                        var seccionModal = ".seccionModal2";
                        var seccionContenedor = ".contenedor2";

                        if (divModal) {
                            seccionModal = "#" + divModal;
                        }

                        if (divContenedor) {
                            seccionContenedor = "#" + divContenedor;
                        }

                        $.ajax({
                            url: 'Disposicion',
                            data: {
                                xid_detalle_infraccion: itemDataRuta.XID_DETALLE_INFRACCION
                                , xtitle: array[1]
                                , xruta: array[0]
                                , xflg_copiado: itemDataRuta.FLG_COPIADO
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
            });
        }
        else {
            bootbox.alert("Debe seleccionar un paso");
        }
    });

});





function cargarGridRuta() {

    $("#gridRuta").html('');

    var dataSource = new kendo.data.DataSource({
            transport: {
                read: {
                    type: "POST",
                    url: "/BandejaInfraccion/ListaRutaExpedienteDGAC",
                    contentType: "application/json",
                    dataType: 'json'
                },
                parameterMap: function (options, operation) {
                    return JSON.stringify({ xid_infraccion: $('#XID_INFRACCION').val(), page: options.page, pageSize: options.pageSize });
                }
            },
            schema: {
                data: "l_GEND_DETALLE_INFRACCION",
                total: "pageSize",
                type: 'json',
                model: {
                    fields: {
                        XID_DETALLE_INFRACCION: { type: "string" },
                        XID_INFRACCION: { type: "string" },
                        NUM_PASO: { type: "string" },
                        XID_RUTA_INFRACCION: { type: "string" },
                        DESC_RUTA: { type: "string" },
                        XID_ESTADO_INFRACCION: { type: "string" },
                        DESC_ESTADO: { type: "string" },
                        STR_TRAMITE: { type: "string" },
                        FLG_EDITAR_PASO: { type: "boolean" },
                        FLG_DISPOSICION: { type: "string" },
                        FLG_COPIADO: { type: "string" },
                        DATO_OBSERVACION: { type: "string" }
                    }
                }
            },
            pageSize: 10,
            serverPaging: true,
            serverFiltering: true,
            serverSorting: true
    });

    var grid = $("#gridRuta").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "single",
        //height: 300,
        change:onChange,
        columns: [
            {
                title: "XID_DETALLE_INFRACCION",
                width: 200,
                hidden:true,
                field: "XID_DETALLE_INFRACCION"
            }, {
                title: "XID_INFRACCION ORIGEN",
                width: 150,
                hidden: true,
                field: "XID_INFRACCION"
            }, {
                title: "<div align='center'><strong>N°</strong></div>",
                width: 50,
                field: "NUM_PASO"
            }, {
                title: "XID_RUTA_INFRACCION",
                width: 150,
                hidden: true,
                field: "XID_RUTA_INFRACCION"
            }, {
                title: "<div align='center'><strong>RUTA</strong></div>",
                width: 250,
                field: "DESC_RUTA"
            }, {
                title: "XID_ESTADO_INFRACCION",
                width: 150,
                hidden: true,
                field: "XID_ESTADO_INFRACCION"
            }, {
                title: "<div align='center'><strong>ESTADO</strong></div>",
                width: 200,
                field: "DESC_ESTADO"
            }, {
                title: "<div align='center'><strong>TRÁMITE</strong></div>",
                width: 200,
                field: "STR_TRAMITE"
            }, {
                title: "<div align='center'><strong>FECHA DOC.</strong></div>",
                width: 120,
                field: "STR_FEC_EMISION"
            }, {
                title: "FLG_DISPOSICION",
                width: 1,
                hidden: true,
                field: "FLG_DISPOSICION"
            }, {
                title: "FLG_COPIADO",
                width: 50,
                hidden: true,
                field: "FLG_COPIADO"
            }, {
                title: "ACCIONES",
                width: 120,
                template: "<div align='center'> # if (FLG_DISPOSICION == '1') {#  <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='top' title='Visualizar Disposicion' onclick='VerDisposicion();' ><span class='glyphicon glyphicon-zoom-in'></span></a>#}# &nbsp;# if (FLG_EDITAR_PASO == true) {#<a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Editar Paso' onclick='EditarPaso();' ><span class='glyphicon glyphicon-pencil'></span></a>&nbsp;<a class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Paso' onclick='EliminarPaso();' ><span class='glyphicon glyphicon-remove'></span></a>#} # </div>"
            }, {
                title: "<div align='center'><strong>OBSERVACION</strong></div>",
                width: 450,
                field: "DATO_OBSERVACION"
            }]
    }).data("kendoGrid");


    

}

function onChange(arg) {
    var entityGrid = $("#gridRuta").data("kendoGrid");
    var selectedItem = entityGrid.dataItem(entityGrid.select());
    $.ajax({
        url: 'VerificaDisposicion',
        data: {
            xid_detalle: selectedItem.XID_DETALLE_INFRACCION
        },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            
            desbloqObject();

            if (!data.rpta)
            {
                $("#btnDisposicion").attr('disabled', 'disabled');
            }
            else {
                $("#btnDisposicion").removeAttr('disabled');
            }
            
        }
    });
    
}

function EditarPaso() {
    var dataDetalleRuta = $("#gridRuta").data("kendoGrid");
    var itemDataRuta = dataDetalleRuta.dataItem(dataDetalleRuta.select());

    if (itemDataRuta != undefined) {
        console.log(itemDataRuta.XID_DETALLE_INFRACCION + '-' + itemDataRuta.DESC_RUTA);

        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: 'DerivarInfraccion',
            data: {
                xid_expediente: itemDataRuta.XID_INFRACCION
                , xid_detalle_expediente: itemDataRuta.XID_DETALLE_INFRACCION
                , xid_ruta: itemDataRuta.XID_RUTA_INFRACCION
                , xid_accion: itemDataRuta.XID_ESTADO_INFRACCION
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

function VerDisposicion()
{
    var dataDetalleRuta = $("#gridRuta").data("kendoGrid");
    var itemDataRuta = dataDetalleRuta.dataItem(dataDetalleRuta.select());

    if (itemDataRuta != undefined) {
        $.ajax({
            url: 'EvaluaDisposicion',
            data: { xid_unidad_organica: itemDataRuta.XID_RUTA_INFRACCION, xid_unidad_accion: itemDataRuta.XID_ESTADO_INFRACCION },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                //console.log(data);
                var array = data.split("*");
                if (array[0].length == 0) {
                    bootbox.alert("Este paso no esta habilitado para adicionar una disposicion / sancion");
                }
                else {

                    var divModal = $(this).attr('data-div');
                    var divContenedor = $(this).attr('data-contenedor');

                    var seccionModal = ".seccionModal2";
                    var seccionContenedor = ".contenedor2";

                    if (divModal) {
                        seccionModal = "#" + divModal;
                    }

                    if (divContenedor) {
                        seccionContenedor = "#" + divContenedor;
                    }

                    $.ajax({
                        url: 'ViewDisposicion',
                        data: {
                            xid_detalle_infraccion: itemDataRuta.XID_DETALLE_INFRACCION
                            , xtitle: array[1]
                            , xruta: array[2]
                            , xflg_copiado: itemDataRuta.FLG_COPIADO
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
        });
    }
}

function EliminarPaso() {
    var dataDetalleRuta = $("#gridRuta").data("kendoGrid");
    var itemDataRuta = dataDetalleRuta.dataItem(dataDetalleRuta.select());

    if (itemDataRuta != undefined) {
        console.log(itemDataRuta.XID_DETALLE_INFRACCION + '-' + itemDataRuta.DESC_RUTA);

        bootbox.confirm("¿Estas seguro de eliminar el paso?", function (result) {
            if (result) {
            
                $.ajax({
                    url: 'EliminarPasoInfraccion',
                    data: {
                        xid_expediente: itemDataRuta.XID_INFRACCION
                        , xid_detalle_expediente: itemDataRuta.XID_DETALLE_INFRACCION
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
                            cargarGridRuta();

                        }
                    }
                });
            
            }
        });

    }
}

