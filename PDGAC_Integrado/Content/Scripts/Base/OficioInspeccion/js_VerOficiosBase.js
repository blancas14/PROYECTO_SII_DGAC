$(document).ready(function () {


    cargarVerOficiosBase();

});

function cargarVerOficiosBase() {

    $("#gridVerOficiosBase").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/OficioInspeccion/ListarVerOficiosBase",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objInspeccionBase: $("#XINSPECCION_BASE").val().trim(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GENM_VER_OFICIOS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_OFICIO_INSPECCION: { type: "string" },                   
                    NUMERO_OFICIO_COMPLETO: { type: "string" },
                    XFECHA_OFICIO: { type: "string" },
                    NUMERO_OFICIO_REFERENCIA: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridVerOficiosBase").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_OFICIO_INSPECCION",
                title: "ID_OFICIO_INSPECCION",
                hidden: true
            }, {
                field: "NUMERO_OFICIO_COMPLETO",
                title: "Nº OFICIO",
                width: 170
            }, {
                field: "XFECHA_OFICIO",
                title: "FECHA OFICIO",
                width: 170
            }, {
                field: "NUMERO_OFICIO_REFERENCIA",
                title: "Nº OFICIO REFERENCIA",
                width: 170
            }]
    }).data("kendoGrid");

}

$("#btnVisualizarOficiosBasePrueba").click(function () {


    var dataVerOficios = $("#gridVerOficiosBase").data("kendoGrid");
    var itemDataVerOficios = dataVerOficios.dataItem(dataVerOficios.select());
    if (itemDataVerOficios != undefined) {

        console.log(itemDataVerOficios.XID_OFICIO_INSPECCION);
        modalAjaxReporte("/OficioInspeccion/VerOficioReporte", { XID_OFICIO_INSPECCION: itemDataVerOficios.XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val() });

    }
    else {
        bootbox.alert("Seleccione un oficio de la tabla!!!");
    }


});

$("#btnVisualizarOficiosBase").click(function () {

    if ($("#TIPO_REPORTE").val() == "") {
        bootbox.alert("Debe seleccionar un tipo de reporte");
    }
    else {
        var dataVerOficios = $("#gridVerOficiosBase").data("kendoGrid");
        var itemDataVerOficios = dataVerOficios.dataItem(dataVerOficios.select());
        if (itemDataVerOficios != undefined) {

            var strRuta = "/OficioWord/ExportToWord?"
            strRuta += "XID_OFICIO_INSPECCION=" + itemDataVerOficios.XID_OFICIO_INSPECCION;
            strRuta += "&XID_TIPO_INSPECCION=" + itemDataVerOficios.XID_TIPO_INSPECCION;
            strRuta += "&TIPO_REPORTE=" + $("#TIPO_REPORTE").val();
            strRuta += "&XID_TIPO_ACTIVIDAD_DS=" + 0;
            console.log(strRuta);
            window.open(strRuta);

            //console.log(itemDataVerOficios.XID_OFICIO_INSPECCION);
            //modalAjaxReporte("/OficioWord/VerOficioReportePV", { XID_OFICIO_INSPECCION: itemDataVerOficios.XID_OFICIO_INSPECCION, XID_TIPO_INSPECCION: $("#XID_TIPO_INSPECCION").val(), TIPO_REPORTE: $("#TIPO_REPORTE").val() });

        }
        else {
            bootbox.alert("Seleccione un oficio de la tabla!!!");
        }
    }



});