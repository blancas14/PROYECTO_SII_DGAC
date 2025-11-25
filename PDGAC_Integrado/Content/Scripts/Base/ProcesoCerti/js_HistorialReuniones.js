$(document).ready(function () {

    CargaListadoReuniones();

    $(".kendoCombo").css("width", "100%").kendoComboBox({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            CargaListadoReuniones();

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    
    $("#btnUpdateActividad").click(function () {

        var dataDetalleReunion = $("#gridReuniones").data("kendoGrid");
        var itemDataReunion = dataDetalleReunion.dataItem(dataDetalleReunion.select());
        if (itemDataReunion != undefined) {
            var url = $(this).attr('data-url') + '?XID_PROCESO_CERTIFICACION=' + itemDataReunion.XID_PROCESO_CERTIFICACION + '&XID_CERTIF_REUNINES=' + itemDataReunion.XID_CERTIF_REUNINES;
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
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });


    $("#btnAdjuntarDocumentos").click(function () {


        var dataDetalleReunion = $("#gridReuniones").data("kendoGrid");
        var itemDataReunion = dataDetalleReunion.dataItem(dataDetalleReunion.select());
        if (itemDataReunion != undefined) {

            //var url = $(this).attr('data-url') + '?xid_certif_reuniones=' + itemDataReunion.XID_CERTIF_REUNINES;
            var url = $(this).attr('data-url') + '?xid_certif_reuniones=' + itemDataReunion.XID_CERTIF_REUNINES + '&xid_proceso_certificacion=' + itemDataReunion.XID_PROCESO_CERTIFICACION;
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

    $("#btnAdjuntarDocumentosItems").click(function () {


        var dataDetalleReunion = $("#gridReuniones").data("kendoGrid");
        var itemDataReunion = dataDetalleReunion.dataItem(dataDetalleReunion.select());
        if (itemDataReunion != undefined) {

            //var url = $(this).attr('data-url') + '?xid_certif_reuniones=' + itemDataReunion.XID_CERTIF_REUNINES;
            var url = $(this).attr('data-url') + '?xid_certif_reuniones=' + itemDataReunion.XID_CERTIF_REUNINES + '&xid_proceso_certificacion=' + itemDataReunion.XID_PROCESO_CERTIFICACION;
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


    $("#btnViewInspectores").click(function () {
        
        var url = $(this).attr('data-url') + '?Index=' + $("#XID_PROCESO_CERTIFICACION").val() + '&xid_certif=' + $("#XID_CETIFICACION").val();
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

    });

    $("#btnViewContactos").click(function () {

        var url = $(this).attr('data-url') + '?XPERSONA_JURIDICA=' + $("#XID_PERSONA_JURIDICA").val() + '&XCERTIFICACION=' + $("#XID_CETIFICACION").val();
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

    });


    $("#btnExportProceso").click(function () {
        fn_ExportarProceso();
    });



    $("#btnViewTime").click(function () {
        var url = $(this).attr("data-url");

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
                bloquoteModal();
            },
            success: function (data) {
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
                desbloqObject();
                desbloqModal();
            },
            error: function (xhr, ajaxOptions, thrownError) {
                desbloqObject();
                desbloqModal();
            }
        });
    });



});

//Excute when close modal
$(document).on('hide.bs.modal', '#contenedor', function () {
    location.reload();
});

function fn_ExportarProceso() {
        var url = $("#btnExportProceso").attr("data-url")+'?';
        var Id_Certificacion = $("#XID_CETIFICACION").val();
        
        url += "Id_Certificacion=" + Id_Certificacion;
        
        console.log(url);
        window.open(url);
    
}

function CargaListadoReuniones() {

    $("#gridReuniones").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ProcesoCerti/ListarHActividades",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_certificacion: $("#XID_CETIFICACION").val(), xid_Fase: $("#cmbFase").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_CERTIF_REUNIONES",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    RNUM: { type: "string" },
                    XID_PROCESO_CERTIFICACION: { type: "string" },
                    XID_CERTIF_REUNINES: { type: "string" },
                    DOC_NUM_ORIGEN_STD: { type: "string" },
                    DOC_STD: { type: "string" },
                    FEC_INGRESO: { type: "string" },
                    ASUNTO_DOC_STD: { type: "string" },
                    XFECHA_DESIGNACION: { type: "string" },
                    FLG_RECEPCIONADO: { type: "boolean" },
                    LOGIN: { type: "string" },
                    FLG_DESIGNADO: { type: "boolean" },
                    DESC_ESTADO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridReuniones").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "RNUM",
                title: "<div style='text-align:center;'><strong>N°</strong></div>",
                width: 35
            }, {
                field: "XID_PROCESO_CERTIFICACION",
                title: "XID_PROCESO_CERTIFICACION",
                hidden: true
            }, {
                field: "XID_CERTIF_REUNINES",
                title: "XID_CERTIF_REUNINES",
                hidden: true
            }, {
                field: "DOC_NUM_ORIGEN_STD",
                title: "<div style='text-align:center;'><strong>DOC. <br>SOLICITANTE</strong></div>",
                width: 100
            }, {
                field: "DOC_STD",
                title: "<div style='text-align:center;'><strong>STD</strong></div>",
                width: 100
            }, {
                field: "FEC_INGRESO",
                title: "<div style='text-align:center;'><strong>INGRESÓ</strong></div>",
                width: 100
            }, {
                field: "ASUNTO_DOC_STD",
                title: "<div style='text-align:center;'><strong>ASUNTO</strong></div>",
                width: 280
            }, {
                field: "XFECHA_DESIGNACION",
                title: "<div style='text-align:center;'><strong>DESIGNADO</strong></div>",
                width: 120
            }, {
                field: "FLG_RECEPCIONADO",
                title: "<div style='text-align:center;'><strong> RECEPCIONO <br>INSPECTOR? </strong></div>",
                template: "# if (FLG_RECEPCIONADO == '1') {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 120
            }, {
                field: "LOGIN",
                title: "<div style='text-align:center;'><strong>DERIVADO A?</strong></div>",
                width: 120
            }, {
                field: "DESC_ESTADO",
                title: "<div style='text-align:center;'><strong>ESTADO</strong></div>",
                width: 100
            }, {
                field: "FLG_DESIGNADO",
                title: "FLG_DESIGNADO",
                hidden: true
            }, ]
    }).data("kendoGrid");
}

