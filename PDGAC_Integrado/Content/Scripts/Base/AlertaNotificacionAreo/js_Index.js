$(document).ready(function () {


    $(window).load(function () {


        CargarGridNotificacionAereo();


            var active_dates = ["01/06/2017", "09/06/2017"];

            $(function () {
                $('#Fech_Notificacion').datetimepicker({
                    inline: true,
                    sideBySide: false,
                    format: "L",
                    daysOfWeekDisabled: [0, 6]//,
                    //disabledDates: ['2017-06-01', '2017-06-09']
                }).on('dp.change', function (e) {
                    var fecha_notif = e.date.format('DD/MM/YYYY');
                    console.log(e.date.format('DD/MM/YYYY'))
                    CargarGridNotificacionAereo(fecha_notif);

                });

            });

    });
});


function CargarGridNotificacionAereo(fecha_notif) {

    $("#gridNotificacionAereo").html('');

  
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AlertaNotificacionAreo/ListarNotificaciones",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objNotificvacion: fecha_notif, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_VENCERT_AERONAVE_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_VENCERT_AERONAVE_PA: { type: "string" },
                    RNUM: { type: "string" },
                    MATRICULA: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    DESC_SERVICIO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

   

    var grid = $("#gridNotificacionAereo").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_VENCERT_AERONAVE_PA",
                title: "ID_VENCERT_AERONAVE_PA",
                hidden: true
            }, {
                field: "RNUM",
                title: "<div style='text-align:center;'><strong>N°</strong></div>",
                width:50
            }, {
                field: "MATRICULA",
                title: "<div style='text-align:center;'><strong>MATRÍCULA</strong></div>",
                width: 100
            }, {
                field: "RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>RAZÓN SOCIAL</strong></div>",
                width: 250
            }, {
                field: "DESC_SERVICIO",
                title: "<div style='text-align:center;'><strong>TIPO DE SERVICIO</strong></div>",
                width: 300
            }, {
                field: "OPCION",
                title: "<div style='text-align:center;'><strong>OPCIÓN</strong></div>",
                template: "<div align='center'> # if (FLG_ESTADO == true) {#  <a class='btn btn-success btn-xs' data-toggle='tooltip' data-placement='top' title='Visualizar Reporte' onclick=VerDisposicion(" + "'" + "#=XID_VENCERT_AERONAVE_PA#" + "'" + "); ><span class='glyphicon glyphicon-zoom-in'></span></a>#}#  </div>",
                width: 100
            }]
    }).data("kendoGrid");

}



function VerDisposicion(id)
{

    //$(location).attr("href", url);

    var url = "/AlertaNotificacionAreo/RptNotificacion?id_Notificacion=" + id;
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
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });


}
