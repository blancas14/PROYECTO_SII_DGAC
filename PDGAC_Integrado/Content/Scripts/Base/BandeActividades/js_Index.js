$(document).ready(function ()
{
    $(window).load(function ()
    {
        cargarGridActividades();
        $("#div_estados").hide();
    });

    $(".KendoCombo1").css("width", "100%").kendoComboBox();

    $("#cmbsituacion").css("width", "100%").kendoComboBox({
        placeholder: "[TODOS]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function ()
        {
            var cmb = this;
            cargarGridActividades();
            var _valor = $("#cmbsituacion").data("kendoComboBox").value();
            if (_valor == '1')
            {
                $("#div_estados").show();
            }
            else
            {
                $("#div_estados").hide();
            }
            $("#l_T_Mae_EstadoRespuesta").data("kendoComboBox").value("");
     
            if (cmb.selectedIndex < 0)
            {
                $("#div_estados").hide();
            }  
        }
    });


    $("#l_T_Mae_EstadoRespuesta").css("width", "100%").kendoComboBox(
    {
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function ()
        { 
            var cmb = this;
            if (cmb.selectedIndex < 0)
            {
                cmb.value('');
            } 
        }
    });

    $("#btnAtenderActividad").click(function ()
    {
        var dataDetalleActividad = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataActividad = dataDetalleActividad.dataItem(dataDetalleActividad.select());
        if (itemDataActividad != undefined)
        {
            /*if (itemDataActividad.ORDEN_FASE != '1')
            {
                var url = $(this).attr('data-ruta') + '?xid_designacion_reunion=' + itemDataActividad.XID_DESIGNACION_REUNION + '&xid_proceso_certificacion=' + itemDataActividad.XID_PROCESO_CERTIFICACION + '&xid_certif_reunines=' + itemDataActividad.XID_CERTIF_REUNINES;
                $(location).attr("href", url);
            }
            else {*/
                var url = $(this).attr('data-url') + '?xid_proceso_certificacion=' + itemDataActividad.XID_PROCESO_CERTIFICACION + '&xid_certif_reunines=' + itemDataActividad.XID_CERTIF_REUNINES + '&xid_designacion_reunion=' + itemDataActividad.XID_DESIGNACION_REUNION;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');

                var seccionModal = ".seccionModal";
                var seccionContenedor = ".contenedor";

                if (divModal)
                {
                    seccionModal = "#" + divModal;
                }

                if (divContenedor)
                {
                    seccionContenedor = "#" + divContenedor;
                }

                $.ajax(
                {
                    url: url,
                    beforeSend: function ()
                    {
                        bloquoteObject();
                    },
                    success: function (data)
                    {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                });
            //}
        }
        else
        {
            bootbox.alert("Debe seleccionar un registro de a tabla");
        }
    });

    //Nuevo boton
    $("#btnItemsValidacion").click(function ()
    {
        var dataDetalleActividad = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataActividad = dataDetalleActividad.dataItem(dataDetalleActividad.select());
        if (itemDataActividad != undefined)
        {

            if (itemDataActividad.ORDEN_FASE != '1' && itemDataActividad.ORDEN_FASE != '5')
            {
                var url = $(this).attr('data-ruta') + '?xid_designacion_reunion=' + itemDataActividad.XID_DESIGNACION_REUNION + '&xid_proceso_certificacion=' + itemDataActividad.XID_PROCESO_CERTIFICACION + '&xid_certif_reunines=' + itemDataActividad.XID_CERTIF_REUNINES;
                $(location).attr("href", url);
            }
            else
            {
                bootbox.alert("Solo esta habilitado a partir de la Fase 2 hasta la fase 4");
            }
        }
        else {
            bootbox.alert("Debe seleccionar un registro de a tabla");
        }
    });

    $("#btnRepuestaXItem").click(function ()
    {
        var dataDetalleColorOjo = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
        if (itemDataColorOjo != undefined)
        {

            if (itemDataColorOjo.ORDEN_FASE != '1' && itemDataColorOjo.ORDEN_FASE != '5')
            {
                var url = $(this).attr('data-url') + '?xid_designacion_reunion=' + itemDataColorOjo.XID_DESIGNACION_REUNION;

                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');

                var seccionModal = ".seccionModal";
                var seccionContenedor = ".contenedor";

                if (divModal)
                {
                    seccionModal = "#" + divModal;
                }

                if (divContenedor)
                {
                    seccionContenedor = "#" + divContenedor;
                }

                $.ajax(
                {
                    url: url,
                    beforeSend: function ()
                    {
                        bloquoteObject();
                    },
                    success: function (data)
                    {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                });
            }
            else
            {
                bootbox.alert("Solo esta habilitado a partir de la Fase 2 hasta la fase 4");
            }
        }
        else
        {
            bootbox.alert("Seleccione un registro");
        }
    });
});

function cargarGridActividades()
{
    $("#gridBandejaInicio").html('');

    var dataSource = new kendo.data.DataSource(
    {
        transport:
        {
            read:
            {
                type: "POST",
                url: "/BandeActividades/ListarProcesoEmpresa",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation)
            {
                return JSON.stringify({ xid_situacion: $("#cmbsituacion").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema:
        {
            data: "l_GEND_DESIGNACION_REUNION",
            total: "pageSize",
            type: 'json',
            model:
            {
                fields:
                {
                    XID_PROCESO_CERTIFICACION: { type: "string" },
                    XID_CETIFICACION: { type: "string" },
                    XID_DESIGNACION_REUNION: { type: "string" },
                    XID_CERTIF_REUNINES: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    RUC: { type: "string" },
                    DESC_GIRO: { type: "string" },
                    ORDEN_FASE: { type: "string" },
                    FEC_INICIO_PROCESO: { type: "string" },
                    STR_FEC_DESIGNACION: { type: "string" },
                    FEC_RESPUESTA: { type: "string" },
                    DESC_ESTADO_RESPUESTA: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridBandejaInicio").kendoGrid(
    {
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
        {
                field: "FLG_RECEPCION",
                template: "# if (FLG_RECEPCION == true) {# <div style='height:10px;width:15px;background-color: green;'></div> # } else {# <div style='height:10px;width:15px;background-color: white;'></div> #} #",
                title: ".",
                width: 40
            }, {
                field: "XID_PROCESO_CERTIFICACION",
                hidden: true
            }, {
                field: "XID_CETIFICACION",
                hidden: true
            }, {
                field: "XID_DESIGNACION_REUNION",
                hidden: true
            }, {
                field: "XID_CERTIF_REUNINES",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>RAZON SOCIAL</strong></div>",
                flex: 1
            }, {
                field: "RUC",
                title: "<div style='text-align:center;'><strong>RUC</strong></div>",
                width: 120
            }, {
                field: "DESC_GIRO",
                title: "<div style='text-align:center;'><strong>PROCESO DE CERTIFICACION</strong></div>",
                flex: 1
            }, {
                field: "ORDEN_FASE",
                title: "<div style='text-align:center;'><strong>FASE</strong></div>",
                width: 100
            }, {
                field: "STR_FEC_DESIGNACION",
                title: "<div style='text-align:center;'><strong>FECHA DE <br> DESIGNACIÓN</strong></div>",
                width: 100
            }, {
                field: "DESC_ESTADO_RESPUESTA",
                title: "<div style='text-align:center;'><strong>ESTADO <br>RESPUESTA</strong></div>",
                width: 120
        }]
    }).data("kendoGrid");
}