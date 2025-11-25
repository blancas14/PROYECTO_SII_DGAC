$(document).ready(function () {
    $(window).load(function () {

        cargarGridDisposicionAlerta();


    });


    $("#gridDisposicionAlertas").on("click", ".k-grid-RptDetailDisposicion", function (e) {
        e.preventDefault();
        var grid = $("#gridDisposicionAlertas").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        var url = '/ProgramacionAlertasJIAC/ProgramacionAlertasJIAC' + '?Index=' + dataItem.XID_ACCION_CONTROL;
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


function cargarGridDisposicionAlerta() {

    $("#gridDisposicionAlertas").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ProgramacionAlertasJIAC/ListarDisposicionAlerta",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: "", page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_ACCION_CONTROL_DGAC",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ACCION_CONTROL: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_NOTIFICACION: { type: "boolean" },
                    CANT_DIAS_VENC_NOTIF: { type: "string" },
                    COLOR: { type: "string" },
                    FLG_CALENDARIO: { type: "boolean" },
                    FLG_CORREO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridDisposicionAlertas").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_ACCION_CONTROL",
                title: "ID_ACCION_CONTROL",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "<div style='text-align:center;'><strong>DESCRIPCIÓN</strong></div>",
                width: 250
            }, {
                field: "COLOR",
                title: "<div style='text-align:center;'><strong>COLOR</strong></div>",
                template: '<div style="width:30px;background:#=COLOR#">&nbsp;</div>',
                width: 100
            }, {
                field: "FLG_NOTIFICACION",
                title: "<div style='text-align:center;'><strong>NOTIFICACIÓN ?</strong></div>",
                template: "# if (FLG_NOTIFICACION == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 120
            }, {
                field: "CANT_DIAS_VENC_NOTIF",
                title: "<div style='text-align:center;'><strong>DIAS <br>(Vencimiento)</strong></div>",
                width: 200
            }, {
                field: "FLG_CALENDARIO",
                title: "<div style='text-align:center;'><strong>VISUALIZAR <br>EN CALENDARIO ?</strong></div>",
                template: "# if (FLG_CALENDARIO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 120
            }, {
                field: "FLG_CORREO",
                title: "<div style='text-align:center;'><strong>NOTIFICACIÓN<br> POR CORREO ?</strong></div>",
                template: "# if (FLG_CORREO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 120
            }, {
                title: "<div align=center><strong>ACCIONES</strong></div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-RptDetailDisposicion' data-toggle='tooltip' data-placement='bottom' title='Parametros para el Vencimiento'><span class='glyphicon glyphicon-edit'></span></a> " +
                          "# if (FLG_NOTIFICACION == true) {# <a class='btn btn-info btn-xs k-grid-RptDetalle' data-toggle='tooltip' data-placement='bottom' title='Ver detalle de alertas'><span class='glyphicon glyphicon-camera'></span></a># }# " +
                          "</div>",
                width: 150
            }]
    }).data("kendoGrid");

}