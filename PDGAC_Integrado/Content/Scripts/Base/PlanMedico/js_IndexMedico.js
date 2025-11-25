$(document).ready(function () {

    gridPlan();

    $("#btnPlanAnual").click(function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridPlan").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            actionRequestGet(url, "Index=" + itemData.XID_PLAN_MEDICO);
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });

    $("#btnProgramacionMensual").click(function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridPlan").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            actionRequestGet(url, "Index=" + itemData.XID_PLAN_MEDICO);
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });
    /*
    $("#btnInspeccion").click(function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridPlan").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            actionRequestGet(url, "Index=" + itemData.XID_PLAN_MEDICO);
        }
        else {
            bootbox.alert("Seleccione un registros!");
        }
    });
    */


    $(".clsProgramada a").on("click", function (e) {
        e.preventDefault();        
        var url = $(this).attr("href");
        if (url !== undefined) {

            var gridData = $("#gridPlan").data("kendoGrid");
            var itemData = gridData.dataItem(gridData.select());
            if (itemData != null) {
                actionRequestGet(url, "Index=" + itemData.XID_PLAN_MEDICO);
            }
            else {
                bootbox.alert("Seleccione un registro!");
            }

        }

    });

    $(".clsNoProgramada a").on("click", function (e) {
        e.preventDefault();
        var url = $(this).attr("href");
        if (url !== undefined) {

            var gridData = $("#gridPlan").data("kendoGrid");
            var itemData = gridData.dataItem(gridData.select());
            if (itemData != null) {
                actionRequestGet(url, "In_Anio=" + itemData.DESCRIPCION_ANO);
            }
            else {
                bootbox.alert("Seleccione un registro!");
            }

        }

    });

    
});
function gridPlan() {
    $("#gridPlan").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PlanMedico/ConsultaPlanMedico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                //string txtMatricula, string txtSerie, string XESTADO, int page = 0, int pageSize = 10
                return JSON.stringify({ page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_Genm_Plan",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PLAN_MEDICO: { type: "string" },
                    DESCRIPCION_ANO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridPlan").kendoGrid({
        dataSource: dataSource,
        dataBound: onDataBound,
        //change: onChange,
        scrollable: true,
        pageable: true,
        selectable: "single",
        columns: [
            {
                field: "XID_PLAN_MEDICO",
                hidden: true
            }, {
                field: "DESCRIPCION_ANO",
                title: "AÑO",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 200
            }]
    }).data("kendoGrid");

}

function onDataBound(e) {
    var Id_Anio = $("#Id_Anio_PA").val();
    console.log(Id_Anio);

    var grid = e.sender;
    console.log(grid);

    $.each(grid.tbody.find('tr'), function () {
        var model = grid.dataItem(this);
        if (model.DESCRIPCION_ANO == Id_Anio) {
            grid.select(this);
            console.log('2');
        }
    });

}

function onChange(e) {
    var selectedRows = this.select();
    var dataItem = this.dataItem(selectedRows);
    console.log(dataItem.DESCRIPCION_ANO);

    $("#HtmlPS").html('');

    $.ajax({
        datatype: 'json',
        url: '/PlanMedico/ListarPlanMedico',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Id_Anio: dataItem.DESCRIPCION_ANO
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                bootbox.alert(data.message);
            } else {
                $("#spanAnio").html(dataItem.DESCRIPCION_ANO);
                $("#HtmlPS").html(data.Str);
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}