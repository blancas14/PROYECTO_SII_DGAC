$(document).ready(function () {
    $(window).load(function () {

    });

    $(".Kendokombo").css("width", "200px").kendoComboBox({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            CargaGridItemsEvaluacion();
        },
    });

    
    CargaGridItemsEvaluacion();

    $("#btnAdjuntarFile").click(function () {

        var dataDetalle = $("#GridhVersions").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());
        if (itemData != undefined) {
            var cont_version = $("#txtContVersion").val();
            var cont_cmbVersion = $("#cmbRevisiones").val();
            if(cont_version==cont_cmbVersion)
            {
                var url = $(this).attr('data-url') + '?xid_hdesignacion_reunion=' + itemData.XID_HDESIGNACION_RESPUESTA + '&xid_orden=' + $("#XID_ORDEN").val();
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
                bootbox.alert("La opcion solo se encuentra habilitado para la última version");
            }
        }
        else {
            bootbox.alert("Seleccione un item de Evaluación");
        }

    });


});


function CargaGridItemsEvaluacion() {
    $("#GridhVersions").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandeActividades/ListarHItemsEvaluacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    xid_designacion_reunion: $('#XID_DESIGNACION_REUNION').val()
                    , xpaso: $('#cmbRevisiones').val()
                });
            }
        },
        schema: {
            data: "l_GEND_HDESIGNACION_RESPUESTA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_HDESIGNACION_RESPUESTA: { type: "string" },
                    XID_AREA_EVALUACION: { type: "string" },
                    DESC_AREA_EVALUACION: { type: "string" },
                    XID_ITEM_GIRO_AREA: { type: "string" },
                    DESC_ITEM_EVALUACION: { type: "string" },
                    XID_TIPO_DOC_TRAMITE: { type: "string" },
                    NUM_DOC_TRAMITE: { type: "string" },
                    XID_ANO: { type: "string" },
                    STR_NUM_DOC_TRAMITE: { type: "string" },
                    STR_FEC_OFICIO: { type: "string" },
                    RESUMEN_RESPUESTA: { type: "string" },
                    FLG_PRESENTO: { type: "string" },
                    XFLG_PRESENTO: { type: "string" }

                }
            }
        },
        //pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });


    var grid = $("#GridhVersions").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        selectable: "simple",
        //height: 400,
        columns: [
             {
                 field: "XID_HDESIGNACION_RESPUESTA",
                 title: "XID_HDESIGNACION_RESPUESTA",
                 hidden: true
             }, {
                 field: "XID_AREA_EVALUACION",
                 title: "XID_AREA_EVALUACION",
                 hidden: true
             }, {
                 field: "DESC_AREA_EVALUACION",
                 title: "<div style='text-align:center;'><strong>AREA</strong></div>",
                 width: 200
             }, {
                 field: "XID_ITEM_GIRO_AREA",
                 title: "XID_ITEM_GIRO_AREA",
                 hidden: true
             }, {
                 field: "DESC_ITEM_EVALUACION",
                 title: "<div style='text-align:center;'><strong>ITEM</strong></div>",
                 width: 350
             }, {
                 field: "XID_TIPO_DOC_TRAMITE",
                 title: "XID_TIPO_DOC_TRAMITE",
                 hidden: true
             }, {
                 field: "NUM_DOC_TRAMITE",
                 title: "NUM_DOC_TRAMITE",
                 hidden: true
             }, {
                 field: "XID_ANO",
                 title: "XID_ANO",
                 hidden: true
             }, {
                 field: "STR_NUM_DOC_TRAMITE",
                 title: "<div style='text-align:center;'><strong>DOCUMENTO</strong></div>",
                 width: 150
             }, {
                 field: "STR_FEC_OFICIO",
                 title: "<div style='text-align:center;'><strong>FECHA</strong></div>",
                 width: 100
             }, {
                 field: "RESUMEN_RESPUESTA",
                 title: "<div style='text-align:center;'><strong>RESPUESTA</strong></div>",
                 width: 350
             }, {
                 field: "FLG_PRESENTO",
                 title: "FLG_PRESENTO",
                 hidden: true
             }, {
                 field: "XFLG_PRESENTO",
                 title: "<div style='text-align:center;'><strong>ESTADO</strong></div>",
                 width: 100
             }]
    }).data("kendoGrid");


}