$(document).ready(function () {
    
    $("#txtTemporada").kendoComboBox({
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


    cargarGrid();

    $("#btnRegTemporada").click(function () {

        modalAjaxRequestGet("/TemporadaSlot/addTemporada", "", "", "");

    });
    
    $("#btnVerSuceso").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/BandejaSucesoNO/IndexAdmin';

            var url = urlx + '?Index=' + itemDatadetalle.XID_SUCESO_NO + '&Tipo=' + itemDatadetalle.ID_TIPO_SUCESO_NO;
            
            

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnBuscar").click(function () {
        
        cargarGrid();
    });

    $("#btnExcelNotam").click(function () {

        if (validDatosExcel()) {
            if (validFecha()) {
                
                var Id_Aerodromo = $('#txtAerodromo').val();
                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();

                var strRuta = "/Notam/ExportarExcel?"

                strRuta += "Id_Aerodromo=" + Id_Aerodromo;
                strRuta += "&str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;

                window.open(strRuta);

            }
        }
    });

    $("#grid").on("click", ".k-grid-Editar", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem.XID_TEMPORADA_SLOT);       

        modalAjaxRequestGet("/TemporadaSlot/addTemporada", "", "", 'Index=' + dataItem.XID_TEMPORADA_SLOT);

    });


});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TemporadaSlot/ListaTemporada",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Temporada: $('#txtTemporada').val(),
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
                    XID_TEMPORADA_SLOT: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ABREVIATURA: { type: "string" },
                    DESC_FECHA_INICIO: { type: "string" },
                    ESTADO_REGISTRO: { type: "string" },
                    DESC_FECHA_FIN: { type: "string" },
                    LOGIN: { type: "string" },
                    FECHA_REGISTRO: { type: "string" }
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
                field: "XID_TEMPORADA_SLOT",
                title: "XID_TEMPORADA_SLOT",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                width: 150
            }, {
                field: "ABREVIATURA",
                title: "ABREVIATURA",
                width: 150
            }, {
                field: "DESC_FECHA_INICIO",
                title: "FECHA INICIO",
                width: 150
            }, {
                field: "DESC_FECHA_FIN",
                title: "FECHA FIN",
                width: 150
            }, {
                field: "ESTADO_REGISTRO",
                title: "ESTADO",
                template: function (dataItem) {
                    var claseCSS = '';
                    var txtEstado = '';
                    
                    if (dataItem.ESTADO_REGISTRO === "1") {
                        txtEstado = 'Activo';
                        claseCSS = 'badge badge-finalizado';

                    } else {
                        txtEstado = 'Inactivo';
                        claseCSS = 'badge badge-tramite';
                    }
                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + txtEstado + '</span></div>';
                },
                width: 150
            }, {
                field: "LOGIN",
                title: "USUARIO",
                width: 150,
                hidden: true
            }, {
                field: "FECHA_REGISTRO",
                title: "FECHA REGISTRO",
                width: 150,
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                    "<a class='btn btn-primary btn-xs k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Editar Temporada'><span class='glyphicon glyphicon-pencil'></span></a> " +
                            "</div>",
                width: 90
            }]
    }).data("kendoGrid");

}


