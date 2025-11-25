
$(document).ready(function () {

    cargarGridInspectores();

});


function cargarGridInspectores() {

    $("#gridInspectoresRai").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CargaReportesRai/ListarInspectores",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPersonaJuridica: $("#XID_PERSONA_JURIDICA").val() });
            }
        },
        schema: {
            data: "l_GENM_TIPO_INSPECTOR_EMP_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    ID_GIRO: { type: "string" },
                    XID_GIRO: { type: "string" },
                    ID_HABILITACION: { type: "string" },
                    XID_HABILITACION: { type: "string" },
                    ID_PERSONA_JURIDICA: { type: "string" },
                    XINSPECTOR: { type: "string" },
                    XNOMBREINSPECTOR: { type: "string" },
                    XID_TIPO_INSPECTOR: { type: "string" },
                    XTIPOINSPECTOR: { type: "string" }

                }
            }
        },
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridInspectoresRai").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        //selectable: "multiple",
        columns: [
            {
                title: "MARCAR",
                width: 80,                        
                template: "<input type='checkbox' id='chbTodos1' class='checkbox' />"

            }, {
                field: "ID_GIRO",
                title: "ID_GIRO",
                hidden: true
            }, {
                field: "XID_GIRO",
                title: "GIRO",
                width : 250
            }, {
                field: "ID_HABILITACION",
                title: "ID_HABILITACION",
                hidden: true
            }, {
                field: "XID_HABILITACION",
                title: "HABILITACION",
                width: 120
            }, {
                field: "ID_PERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XINSPECTOR",
                title: "XINSPECTOR",
                hidden: true
            }, {
                field: "XNOMBREINSPECTOR",
                title: "NOMBRE",
                width: 300
            }, {
                field: "XID_TIPO_INSPECTOR",
                title: "XID_TIPO_INSPECTOR",
                hidden: true
            }, {
                field: "XTIPOINSPECTOR",
                title: "CARGO",
                width: 120
            }]
    }).data("kendoGrid");



}