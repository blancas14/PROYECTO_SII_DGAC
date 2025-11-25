$(document).ready(function () {
    

        $("#descripcion").focus();

        cargarGridUnidadAccion();

        $("#btnBuscarUnidadAccion").click(function () {
            cargarGridUnidadAccion();

        });

        $("#btnLimpiarUnidadAccion").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridUnidadAccion();
        });



        $("#addNewUnidadAccion").click(function () {

            var url = $(this).attr('data-url') + '?IndexUnidad=' + $("#XID_UNIDAD_ORGANICA").val() + '&IndexUnidadAccion=' + $("#XID_UNIDAD_ACC").val();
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
 

        });

        $("#addModifyUnidadAccion").click(function () {


            var dataDetalleUnidadAccion = $("#gridUnidadAccion").data("kendoGrid");
            var itemDataUnidadAccion = dataDetalleUnidadAccion.dataItem(dataDetalleUnidadAccion.select());
            if (itemDataUnidadAccion != undefined) {

                var url = $(this).attr('data-url') + '?IndexUnidad=' + itemDataUnidadAccion.XID_UNIDAD_ORGANICA + '&IndexUnidadAccion=' + itemDataUnidadAccion.XID_UNIDAD_ACCION;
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
                bootbox.alert("Seleccione un registro de la tabla");
            }


        });


    
});

function cargarGridUnidadAccion() {

    $("#gridUnidadAccion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/UnidadOrganica/ListarAcciones",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_unidad: $('#XID_UNIDAD_ORGANICA').val(), objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_UNIDAD_ACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_UNIDAD_ACCION: { type: "string" },
                    XID_UNIDAD_ORGANICA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESC_ESTADO: { type: "string" },
                    COLOR: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridUnidadAccion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_COLOR_OJO",
                title: "ID_COLOR_OJO",
                hidden: true
            }, {
                field: "XID_UNIDAD_ORGANICA",
                title: "XID_UNIDAD_ORGANICA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "<div align='center'>ACCIÓN A REALIZAR</div>",
                flex: 1
            }, {
                field: "DESC_ESTADO",
                title: "<div align='center'>ESTADO</div>",
                flex: 1
            }, {
                field: "COLOR",
                title: "<div align='center'>COLOR</div>",
                template: '# if (COLOR.length>0) {# <div style="border-style: solid ;width:30px;background:#=COLOR#">&nbsp;</div>#}#',
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}