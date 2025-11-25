$(document).ready(function () {

    $("#XMES").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_MES",
        filter: "contains",
        open: function () {
            $("#XMES").data("kendoComboBox").value("");
            $("#XMES").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XANO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XANO",
        filter: "contains",
        open: function () {
            $("#XANO").data("kendoComboBox").value("");
            $("#XANO").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#txtRazonSocial").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#txtRazonSocial").data("kendoComboBox").value("");
            $("#txtRazonSocial").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } 
        },
    });

    $("#btnBuscarInspecciones").click(function () {

        //$('#GridInspeccionBase').data('kendoGrid').dataSource._destroyed = [];
        $('#gridInspecciones').data('kendoGrid').dataSource.read();
        $('#gridInspecciones').data('kendoGrid').refresh();

    });

    $("#btnLimpiarInspecciones").click(function () {
        $("#XMES").data("kendoComboBox").value('');
        $("#XANO").data("kendoComboBox").value('');
        $("#txtRazonSocial").data("kendoComboBox").value('');

        $('#gridInspecciones').data('kendoGrid').dataSource.read();
        $('#gridInspecciones').data('kendoGrid').refresh();

    });

    cargarGridInspecciones();
        
    
});





function cargarGridInspecciones() {
    $("#gridInspecciones").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Inspeccion/ListarInspecciones",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPersonaJuridica: $("#txtRazonSocial").val(), objMes: $("#XMES").val(), objAno: $("#XANO").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_INSPECCIONES",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XPERSONA_JURIDICA: { type: "string" },
                    XID_MES: { type: "string" },
                    XID_ANIO: { type: "string" },
                    DES_RAZON_SOCIAL: { type: "string" },
                    DES_MES: { type: "string" },
                    DES_ANIO: { type: "string" },
                    XTIPO_INSPECCION: { type: "string" },
                    DES_TIPO_INSPECCION: { type: "string" },
                    ID_DIRECCION_COORDINACION: { type: "string" }
                    
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridInspecciones").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        detailTemplate: '<div class="gridDetInspecciones"></div>',
        height: 550,
        detailInit: detailInit,
        columns: [
            {
                field: "XPERSONA_JURIDICA",
                title: "XPERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XID_MES",
                title: "XID_MES",
                hidden: true
            }, {
                field: "XID_ANIO",
                title: "XID_ANIO",
                hidden: true
            }, {
                field: "XTIPO_INSPECCION",
                title: "XTIPO_INSPECCION",
                hidden: true
            }, {
                field: "DES_RAZON_SOCIAL",
                title: "RAZON SOCIAL",
                width: 180
            }, {
                field: "DES_ANIO",
                title: "AÑO",
                width: 60
            }, {
                field: "DES_MES",
                title: "MES",
                width: 60
            }, {
                field: "DES_TIPO_INSPECCION",
                title: "TIPO INSPECCION",
                width: 60
            }, {
                field: "ID_DIRECCION_COORDINACION",
                title: "COORDINACION",
                width: 60,
                hidden: true
            }
        ]
    }).data("kendoGrid");
}



function detailInit(e) {
    var coordinacion_tecnica = e.data.ID_DIRECCION_COORDINACION;


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Inspeccion/ListarInspeccionesDetalle",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPersonaJuridica: e.data.XPERSONA_JURIDICA, objMes: e.data.XID_MES, objAno: e.data.XID_ANIO, objTipoInspeccion: e.data.XTIPO_INSPECCION, objDireccionCoordinacion: e.data.ID_DIRECCION_COORDINACION, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_INSPECCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XINSPECCION: { type: "string" },
                    XACTIVIDAD_DS: { type: "string" },
                    XTIPO_ACTIVIDAD_DS: { type: "string" },
                    XGIRO: { type: "string" },
                    XAERODROMO: { type: "string" },
                    XCIUDAD: { type: "string" },
                    DES_OACI_NAV: { type: "string" },
                    DES_AER_NAV: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var detailRow = e.detailRow;
    
    /*
    detailRow.find(".tabstrip").kendoTabStrip({
        animation: {
            open: { effects: "fadeIn" }
        }
    });
    */
    if (coordinacion_tecnica == 49 || coordinacion_tecnica == 51) {

        detailRow.find(".gridDetInspecciones").kendoGrid({

            dataSource: dataSource,
            scrollable: false,
            sortable: true,
            pageable: true,
            columns: [
                {
                    field: "XINSPECCION",
                    title: "XINSPECCION",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XACTIVIDAD_DS",
                    title: "XACTIVIDAD_DS",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XTIPO_ACTIVIDAD_DS",
                    title: "TIPO ACTIVIDAD",
                    width: 180
                }, {
                    field: "XGIRO",
                    title: "GIRO",
                    flex: 1,
                    width: 90
                }, { command: { text: "Ver Inspección", click: showInspeccion }, title: " Accion ", width: 90 }]
        });

    }
    else if (coordinacion_tecnica == 50)
    {
        detailRow.find(".gridDetInspecciones").kendoGrid({

            dataSource: dataSource,
            scrollable: false,
            sortable: true,
            pageable: true,
            columns: [
                {
                    field: "XINSPECCION",
                    title: "XINSPECCION",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XACTIVIDAD_DS",
                    title: "XACTIVIDAD_DS",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XTIPO_ACTIVIDAD_DS",
                    title: "TIPO ACTIVIDAD",
                    width: 180
                }, {
                    field: "XGIRO",
                    title: "GIRO",
                    flex: 1,
                    width: 90
                }, {
                    field: "DES_AER_NAV",
                    title: "OACI AER",
                    width: 90
                }, {
                    field: "DES_OACI_NAV",
                    title: "OACI NAV",
                    width: 90
                }, { command: { text: "Ver Inspección", click: showInspeccion }, title: " Accion ", width: 90 }]
        });
    }
    else if (coordinacion_tecnica == 52) {
        detailRow.find(".gridDetInspecciones").kendoGrid({

            dataSource: dataSource,
            scrollable: false,
            sortable: true,
            pageable: true,
            columns: [
                {
                    field: "XINSPECCION",
                    title: "XINSPECCION",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XACTIVIDAD_DS",
                    title: "XACTIVIDAD_DS",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XTIPO_ACTIVIDAD_DS",
                    title: "TIPO ACTIVIDAD",
                    width: 180
                }, {
                    field: "XCIUDAD",
                    title: "CIUDAD",
                    width: 90
                }, {
                    field: "XGIRO",
                    title: "GIRO",
                    flex: 1,
                    width: 90
                }, { command: { text: "Ver Inspección", click: showInspeccion }, title: " Accion ", width: 90 }]
        });
    }
    else {
        detailRow.find(".gridDetInspecciones").kendoGrid({

            dataSource: dataSource,
            scrollable: false,
            sortable: true,
            pageable: true,
            columns: [
                {
                    field: "XINSPECCION",
                    title: "XINSPECCION",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XACTIVIDAD_DS",
                    title: "XACTIVIDAD_DS",
                    width: "70px",
                    hidden: true
                }, {
                    field: "XTIPO_ACTIVIDAD_DS",
                    title: "TIPO ACTIVIDAD",
                    width: 180
                }, {
                    field: "XGIRO",
                    title: "GIRO",
                    flex: 1,
                    width: 90
                }, {
                    field: "XAERODROMO",
                    title: "AERODROMO",
                    width: 90
                }, { command: { text: "Ver Inspección", click: showInspeccion }, title: " Accion ", width: 90 }]
        });
    }

}



function showInspeccion(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem);
    //alert(dataItem.XID_INSPECCION_BASE);


        var url = '/Inspeccion/InspeccionValidarOficio?IDINSPECCION=' + dataItem.XINSPECCION + '&ID_ACTIVIDAD=' + dataItem.XACTIVIDAD_DS ;
        console.log(url);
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

                if (data.rpta == "1") {
                    bootbox.alert("No se han registrado todos los datos");
                    desbloqObject();
                } else {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            }
        });
    
}