$(function () {

    $("#txtIdPersonaJuridica").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#txtAnio").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    CargargridNotificacion();

    $("#frmNotificacion").submit(function (e) {
        e.preventDefault();
        CargargridNotificacion();
    });

    $("#btnAddRegistro").click(function () {

        modalAjaxRequestGet("/NotificacionFO/addNotificacionAga", "", "", "");

    });


    $("#btnVerRegistro").click(function () {


        var dataDetalle = $("#gridNotificacion").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/PlanAccionSSP/Index';

            var url = urlx + '?Index=' + itemDatadetalle.XID_NOTIFICACION_FO;

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#gridNotificacion").on("click", ".k-grid-VerSuceso", function (e) {
        e.preventDefault();

        var grid = $("#gridNotificacion").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        
        modalAjaxRequestGet("/NotificacionFO/VerNotificacionAga", "", "", "Index=" + dataItem.XID_NOTIFICACION_FO );

    });

});


function CargargridNotificacion() {
    $("#gridNotificacion").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/NotificacionFO/ListarNotificacion"
            },
            parameterMap: function (options, operation) {
                return {
                    Id_Persona_Juridica: $("#txtIdPersonaJuridica").val(),
                    Id_Tipo_Suceso: $("#txtTipoSuceso").val(),
                    Id_Numero: $("#txtNumeroNotificacion").val(),
                    Id_Anio: $("#txtAnio").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "l_Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_NOTIFICACION_FO: { type: "string" },
                    FECHA_NOTI: { type: "string" },
                    NUM_ANO_NOTI: { type: "string" },
                    ID_SITUACION_FO: { type: "string" },
                    DESC_SITUACION: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridNotificacion").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_NOTIFICACION_FO",
                title: "XID_NOTIFICACION_FO",
                hidden: true
            }, {
                field: "NUM_ANO_NOTI",
                title: "CÓDIGO",
                flex: 1
                //width: 100
            }, {
                field: "FECHA_NOTI",
                title: "FECHA NOTIFICACIÓN",
                flex: 1
                //width: 200
            }, {
                field: "DESC_SITUACION",
                title: "SITUACIÓN",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    var claseCSS = '';

                    if (dataItem.ID_SITUACION_FO === "1") {
                        claseCSS = 'badge badge-tramite';

                    } else if (dataItem.ID_SITUACION_FO === "2") {
                        claseCSS = 'badge badge-derivado';
                    } else if (dataItem.ID_SITUACION_FO === "3") {
                        claseCSS = 'badge badge-recepcion';
                    } else {
                        claseCSS = 'badge badge-finalizado';
                    }
                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_SITUACION + '</span></div>';
                },
                width: 150
            }, {
                title: "<div align=center>...</div>",
                template: " <div align=center> " +                    
                    "<a class='btn btn-primary btn-xs k-grid-VerSuceso' data-toggle='tooltip' data-placement='bottom' title='Información de la Notificación'><span class='glyphicon glyphicon-zoom-in'></span></a>" +
                    "</div>",
                width: 70
            }]
    });
}
