$(document).ready(function () {

    $("#xtipoContrato").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

        }
    });


    cargarTrabajadorDGAC();
   
    $("#btnBuscarTrabadorDGAC").click(function (e) {
        e.preventDefault();
        cargarTrabajadorDGAC();
    });

    $('#NOMBRE_COMPLETO').keypress(function (e) {
        
        if (e.keyCode == 13 && $.trim($(this).val()).length > 0) {
            
            cargarTrabajadorDGAC();
           
        }
    });


    $("#addNewTrabajador").click(function () {

        var url = $(this).attr('data-url');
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

    $("#addModifyTrabajador").click(function () {


        var dataDetalle = $("#gridTrabajadorDGAC").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());
        if (itemData != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemData.XID_TRABAJADOR;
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
            bootbox.alert("Seleccione un trabajador de la tabla");
        }


    });

    $("#addModifyDP").click(function () {


        var dataDetalle = $("#gridTrabajadorDGAC").data("kendoGrid");
        var itemData = dataDetalle.dataItem(dataDetalle.select());
        if (itemData != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemData.XID_TRABAJADOR;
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
            bootbox.alert("Seleccione un trabajador de la tabla");
        }


    });

    $("#gridTrabajadorDGAC").on("click", ".k-grid-RegistrarCursos", function (e) {
        e.preventDefault();
        var grid = $("#gridTrabajadorDGAC").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        //console.log(dataItem.XID_TRABAJADOR);
        

        var url = "/CapacitacionPersonal/Cursos?Index=" + dataItem.XID_TRABAJADOR;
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

    $("#EventViewPrograma").click(function () {
        EventViewPrograma('EventViewPrograma');
    })

});

function EventViewPrograma(BtnaViewProgram) {

    var dataDetalleTrabajador = $("#gridTrabajadorDGAC").data("kendoGrid");
    var itemDataTrabajador = dataDetalleTrabajador.dataItem(dataDetalleTrabajador.select());
    if (itemDataTrabajador != undefined) {
        var url = $("#" + BtnaViewProgram).attr('data-url') + '?xid_trabajador=' + itemDataTrabajador.XID_TRABAJADOR;
        $(location).attr("href", url);
    }
    else {
        bootbox.alert("Seleccione un trabajador");
    }

}

function cargarTrabajadorDGAC() {

    $("#gridTrabajadorDGAC").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Trabajador/ListarTrabajador",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    nombre_completo: $('#NOMBRE_COMPLETO').val(),
                    tipo_contrato: $.trim($("#xtipoContrato").data("kendoMultiSelect").value().join()),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_T_GENM_TRABAJADOR",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_TRABAJADOR: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    CARGO: { type: "string" },
                    DIRECCION_MTC: { type: "string" },
                    COORDINACION_TECNICA: { type: "string" },
                    ESPECIALIDAD: { type: "string" },
                    CONTRATO: { type: "string" },
                    ANIO_INGRESO: { type: "string" },
                    LOGIN: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    ARCHIVO_FOTO: { type: "string" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTrabajadorDGAC").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_TRABAJADOR",
                title: "XID_TRABAJADOR",
                hidden: true
            },{
                field: "LOGIN",
                title: "LOGIN",
                hidden: true
            },{
                field: "ARCHIVO_FOTO",
                title: "<div align='center'>FOTO</div>",
                width: 70,
                template: '<div align="center"><img class="customer-photo" src="data:image/png;base64,#:ARCHIVO_FOTO#" width="75px;"  /></div>'
            },{
                field: "NOMBRE_COMPLETO",
                title: "<div align='center'>NOMBRE</div>",
                width: 220
            }, {
                field: "DIRECCION_MTC",
                title: "<div align='center'>DIRECCIÓN</div>",
                width: 250
            }, {
                field: "COORDINACION_TECNICA",
                title: "<div align='center'>COORDINACIÓN TÉCNICA</div>",
                width: 300
            }, /*{
                field: "ANIO_INGRESO",
                title: "<div align='center'>AÑO DE<br> INGRESO</div>",
                width: 100,
                template: "<div align='center'>#=ANIO_INGRESO#</div>"
            }, {
                field: "CONTRATO",
                title: "<div align='center'>CONTRATO</div>",
                width: 120
            }, {
                field: "ESPECIALIDAD",
                title: "<div align='center'>ESPECIALIDAD</div>",
                width: 150
            }, */{
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>Activo</span> # } else {# <span class='badge badge-light'>Inactivo</span> #} #",
                width: 100
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-RegistrarCursos' data-toggle='tooltip' data-placement='bottom' title='Ver listado de cursos'><span class='fa fa-search'>&nbsp;<span class='fa fa-book'></span></a> " +
                            "</div>",
                width: 100
                }]
    }).data("kendoGrid");

}

function ResetTextBox() {
    $("#ID_PERSONA_NATURAL").val(0);
    $("#FULLNAME_PERSONA_NATURAL").val("");
    $("#FULLNAME_PERSONA_NATURAL").prop("readonly", false);
}

function SaveTrabajadores(varId) {
    $.ajax({
        dataType: "json",
        url: "/Trabajador/SaveTrabajadores",
        beforeSend: function (xhr, settings) {
            ($("#ID_PERSONA_NATURAL").val() == 0) && $("#FULLNAME_PERSONA_NATURAL").val("");

            (kendo.parseDate($("#FEC_CONTRATO").val()) == null) && $("#FEC_CONTRATO").val("");

            (kendo.parseDate($("#FEC_FIN").val()) == null) && $("#FEC_FIN").val("");

            settings.url = settings.url + "?" + $(varId).serialize();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                //window.location = data.url;
                window.location.reload(true);
            }
        }
    });
}