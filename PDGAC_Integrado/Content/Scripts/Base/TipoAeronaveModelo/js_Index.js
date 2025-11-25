$(document).ready(function () {

    cargarGridTipoModeloAeronavePA();

    $("#btnBuscarTipoAeronaveModelo").submit(function (e) {
        e.preventDefault();
        cargarGridTipoModeloAeronavePA();

    });

    $("#btnLimpiarTipoAeronaveModelo").click(function () {
        $("#txtDescripcion").val('');
        $("#txtAbreviacion").val('');

        cargarGridTipoModeloAeronavePA();
    });

    $("#addNewTipoAeronaveModelo").click(function () {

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

    $("#gridTipoModeloAeronavePA").on("click", ".k-grid-EditarTipoModeloAeronave", function (e) {
        e.preventDefault();
        var grid = $("#gridTipoModeloAeronavePA").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XID_TIPO_AERONAVE_MODELO);
       
        
        var url = '/TipoAeronaveModelo/TipoAeronaveModelo?Index=' + dataItem.XID_TIPO_AERONAVE_MODELO;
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

    $("#gridTipoModeloAeronavePA").on("click", ".k-grid-Funcion", function (e) {
        e.preventDefault();
        var grid = $("#gridTipoModeloAeronavePA").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XID_TIPO_AERONAVE_MODELO);

        
        var url = '/NaveLicenciaHabilitacion/NaveLicenciaHabilitacion?Index=' + dataItem.XID_TIPO_AERONAVE_MODELO;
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

});

function cargarGridTipoModeloAeronavePA() {
    
    $("#gridTipoModeloAeronavePA").html('');
    var dataSourceTipoModeloAeronavePA = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/TipoAeronaveModelo/ListarTipoAeronaveModelo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#txtDescripcion').val(), objAbreviacion: $('#txtAbreviacion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_TIPO_AERONAVE_MODELO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_AERONAVE_MODELO: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ABREVIACION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoModeloAeronavePA").kendoGrid({

        dataSource: dataSourceTipoModeloAeronavePA,
        scrollable: true,
        pageable: true,
        //detailTemplate: '<div class="gridDetTipoModeloAeronavePA"></div>',
        //detailInit: detailInit,
        columns: [
            {
                field: "XID_TIPO_AERONAVE_MODELO",
                title: "ID_TIPO_AERONAVE_MODELO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCION",
                flex: 1
            }, {
                field: "ABREVIACION",
                title: "ABREVIACION",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO?",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-EditarTipoModeloAeronave' data-toggle='tooltip' data-placement='bottom' title='Editar Tipo Modelo Aeronave'><span class='glyphicon glyphicon-edit'></span></a> " +
                          "<a class='btn btn-primary btn-xs k-grid-Funcion' data-toggle='tooltip' data-placement='bottom' title='Asignar Tipos de Tripulación/Licencia/Habilitación'><i class='fa fa-paperclip'></i></a> " +
                          "</div>",
                width: 100
            }]
    }).data("kendoGrid");

    
}
/*
function detailInit(e) {
    var dataSourceAsociadaDet = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/TipoAeronaveModelo/ListarTpmodeloAeronaveDetalle",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objTipoAeronaveModelo: e.data.XID_TIPO_AERONAVE_MODELO });
            }
        },
        schema: {
            data: "l_GEND_TP_AERO_MOD_MODELO_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TP_AERO_MOD_MODELO_PA: { type: "string" },
                    DES_ABREVIACION: { type: "string" },
                    DES_MODELO_AERONAVE: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var detailRow = e.detailRow;
    
    detailRow.find(".gridDetTipoModeloAeronavePA").kendoGrid({

        dataSource: dataSourceAsociadaDet,
        scrollable: false,
        sortable: true,
        //selectable: true,
        //change: onChangeAsociadas,
        columns: [
            {
                field: "XID_TP_AERO_MOD_MODELO_PA",
                title: "ID_TP_AERO_MOD_MODELO_PA",
                hidden: true
            }, {
                field: "DES_MODELO_AERONAVE",
                title: "MODELO ESPECIFICO",
                flex: 1
            }, {
                field: "DES_ABREVIACION",
                title: "ABREVIACION",
                flex: 1
            }]
    });
}*/