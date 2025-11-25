$(document).ready(function () {

    cargarGridListaAccidente();


    $("#btnAddAccidente").click(function () {

        var url = $(this).attr('data-url') + '?xid_aeronave_pa=' + $("#XID_AERONAVE_PA").val() + '&contregistro=' + $("#CONTREGISTRO").val() ;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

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

    $("#btnEditAccidente").click(function () {


        var dataDetallAccidente = $("#gridListaAccidentes").data("kendoGrid");
        var itemDataAccidente = dataDetallAccidente.dataItem(dataDetallAccidente.select());
        
        
        if (itemDataAccidente != undefined) {

            var url = $(this).attr('data-url') + '?xid_aeronave_pa=' + $("#XID_AERONAVE_PA").val() + '&contregistro=' + $("#CONTREGISTRO").val() + '&corre=' + itemDataAccidente.CORRE + '&xid_accidente_aereo_pa=' + itemDataAccidente.XID_ACCIDENTE_AEREO_PA;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal2";
            var seccionContenedor = ".contenedor2";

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

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#btnAdjuntar").click(function () {

        var dataDetallAccidente = $("#gridListaAccidentes").data("kendoGrid");
        var itemDataAccidente = dataDetallAccidente.dataItem(dataDetallAccidente.select());

        if (itemDataAccidente != undefined) {

            var url = $(this).attr('data-url') + '?xid_accidente_aereo=' + itemDataAccidente.XID_ACCIDENTE_AEREO_PA;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');

                var seccionModal = ".seccionModal2";
                var seccionContenedor = ".contenedor2";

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

            
        }
        else {
            bootbox.alert("Debe seleccionar un registro");
        }
    });

});

function cargarGridListaAccidente() {

    $("#gridListaAccidentes").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AeronaveAccidentes/GetListaAccidentes",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_aeronave_pa: $("#XID_AERONAVE_PA").val(), contregistro: $("#CONTREGISTRO").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_TGEND_ACCIDENTES_AEREO_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {

                    XID_ACCIDENTE_AEREO_PA: { type: "string" },
                    XID_AERONAVE_PA: { type: "string" },
                    CONTREGISTRO: { type: "string" },
                    CORRE: { type: "string" },
                    TIP_ACCIDENTE: { type: "string" },
                    DESC_DANIO: { type: "string" },
                    FECHA: { type: "string" },
                    NOM_PAIS: { type: "string" },
                    LUGAR: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridListaAccidentes").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_ACCIDENTE_AEREO_PA",
                title: "ID_ACCIDENTE_AEREO_PA",
                hidden: true
            }, {
                field: "XID_AERONAVE_PA",
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "CONTREGISTRO",
                title: "CONTREGISTRO",
                hidden: true
            }, {
                field: "CORRE",
                title: "<div align='center'>N°</div>",
                width: 40
            }, {
                field: "TIP_ACCIDENTE",
                title: "<div align='center'>TIPO ACCIDENTE</div>",
                width: 200
            }, {
                field: "DESC_DANIO",
                title: "<div align='center'>DESC DANIO</div>",
                width: 100
            }, {
                field: "FECHA",
                title: "<div align='center'>FECHA</div>",
                width: 150
            }, {
                field: "NOM_PAIS",
                title: "<div align='center'>PAIS</div>",
                width: 200
            }, {
                field: "LUGAR",
                title: "<div align='center'>LUGAR</div>",
                width: 200
            }]
    }).data("kendoGrid");

}