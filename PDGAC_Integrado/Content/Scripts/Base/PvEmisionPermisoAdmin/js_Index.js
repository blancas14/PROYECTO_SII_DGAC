$(document).ready(function () {
    cargarGrid();

    $("#btnBuscar").click(function () {
        cargarGrid();
    });

    $("#btnLimpiar").click(function () {
        $('#CORRELATIVO').val('')
        $('#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL').val('');
        cargarGrid();
    });
    
    $("#grid").on("click", ".k-grid-Visualizar", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            var urlx = '/PvPermisoVuelo/Download_PV';
            var url = urlx + '?XID_PV_EMISION_PERMIS_VUELO=' + itemData.XID_PV_EMISION_PERMIS_VUELO;
            window.location = url;
        }
    });
});

function cargarGrid() {
    $("#grid").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvEmisionPermisoAdmin/ListaPvEmisionPermisoAdmin",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    In_Correlativo: $('#CORRELATIVO').val(),
                    In_Operador_Nombre_Razon: $('#O_GENM_PV_SOLICITUD_PERMISO_O_GEND_PV_DATOS_OPERADOR_NOMBRE_RAZON_SOCIAL').val(),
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
                    XID_PV_EMISION_PERMIS_VUELO: { type: "string" },
                    CORRELATIVO: { type: "string" },
                    NOMBRE_RAZON_SOCIAL: { type: "string" },
                    FECHA_EMISION: { type: "string" },
                    FECHA_PERMISO_INICIO: { type: "string" },
                    FECHA_PERMISO_FIN: { type: "string" }
                },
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
        columns: [
            {
                field: "XID_PV_EMISION_PERMIS_VUELO",
                title: "XID_PV_EMISION_PERMIS_VUELO",
                hidden: true
            }, {
                field: "CORRELATIVO",
                title: "CORRELATIVO",
                width: "150px"
            }, {
                field: "NOMBRE_RAZON_SOCIAL",
                title: "NOMBRE / RAZON SOCIAL",
                width: "300px"
            }, {
                field: "FECHA_EMISION",
                title: "FECHA DE EMISION",
                width: "150px"
            }, {
                field: "FECHA_PERMISO_INICIO",
                title: "FECHA DE INICIO",
                width: "150px"
            }, {
                field: "FECHA_PERMISO_FIN",
                title: "FECHA DE FIN",
                width: "150px"
            }, {
                title: "ACCIONES",
                template: ` <div align=center>
                                <a class='btn btn-default btn-xs k-grid-Visualizar' data-toggle='tooltip' data-placement='bottom' title='DESCARGAR PERMISO DE VUELO' data-original-title='Descargar Permiso de Vuelo'><span class='fa fa-download fa-2x'></span></a>
                            </div>`,
                width: "180px"
            }]
    }).data("kendoGrid");
}