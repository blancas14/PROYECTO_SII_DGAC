$(document).ready(function () {

    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();


    cargarGrid();


    $("#btnBuscar").click(function () {

        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });


    $("#grid").on("click", ".k-grid-DescargarCert", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var strRuta = "/BandejaCertInstructor/DownloadDocumento?"
            strRuta += "Index=" + itemData.NUMERO_GENERADO;
            window.open(strRuta);
        }

    });


});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandejaCertInstructor/ListaCertificado",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    In_Nombre: $('#txtNombre').val(),
                    str_fec_ini: $('#txtFechaIni').val(),
                    str_fec_fin: $('#txtFechaFin').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CERTIFICADO_INSTRUCTOR: { type: "string" },
                    NOMBRE_INSTRUCTOR: { type: "string" },
                    DESC_FECHA_EXPEDICION: { type: "string" },
                    DESC_FECHA_VENCIMIENTO: { type: "string" },
                    ARCHIVO_FOTO: { type: "string" },
                    NUMERO_GENERADO: { type: "string" },
                    DESC_MATERIA: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_CERTIFICADO_INSTRUCTOR",                
                title: "XID_CERTIFICADO_INSTRUCTOR",
                hidden: true
            }, {
                field: "ARCHIVO_FOTO",
                title: "FOTO",
                template: '<div align="center"><img class="customer-photo" src="/Upload/foto_cert_avsec?img=#:ARCHIVO_FOTO#" width="75px;"  /></div>',
                width: "70px"
            }, {
                field: "NOMBRE_INSTRUCTOR",
                title: "INSTRUCTOR",
                flex: 1
            }, {
                field: "DESC_FECHA_EXPEDICION",
                title: "FECHA EXPEDICIÓN",
                width: "150px"
            }, {
                field: "DESC_FECHA_VENCIMIENTO",
                title: "FECHA VENCIMIENTO",
                width: "170px"
            }, {
                field: "DESC_MATERIA",
                title: "MATERIA",
                width: "150px"
            }, {
                field: "NUMERO_GENERADO",
                title: "CÓDIGO",
                width: "120px"
            }, {
                title: "...",
                template: "<div align=center> " +
                          "<a class='btn btn-default btn-xs k-grid-DescargarCert' data-toggle='tooltip' data-placement='bottom' title='DESCARGAR REPORTE' data-original-title='Descargar Reporte' ><span class='fa fa-file-pdf-o fa-2x'></span></a> " +
                          "</div>",
                width: 100
            }]
    }).data("kendoGrid");

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha de expedición inicial valida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha expedición final valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() > $("#txtFechaFin").data("kendoDatePicker").value()) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "La fecha de expedición inicial no dene ser menor que la fecha expedición inicial" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}
