$(document).ready(function () {

    cargarGridConsultaInspectorView();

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
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#filtro_Tipo_Aeronave").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#filtro_Tipo_Aeronave").data("kendoComboBox").value("");
            $("#filtro_Tipo_Aeronave").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#filtro_Tipo_Servicio").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#filtro_Tipo_Servicio").data("kendoComboBox").value("");
            $("#filtro_Tipo_Servicio").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#filtro_Inspeccion").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#filtro_Inspeccion").data("kendoComboBox").value("");
            $("#filtro_Inspeccion").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    

    
    $("#btnBuscarConsultaInspector").click(function () {
        
        //$("#gridConsultaInspector").data("kendoGrid").dataSource.read();
        cargarGridConsultaInspector();
        
    });

    $("#btnLimpiarConsulInspectores").click(function () {

        $("#txtRazonSocial").data("kendoComboBox").value("");
        $("#txtMatricula").val('');
        $("#txtSerie").val('');
        $("#filtro_Tipo_Aeronave").data("kendoComboBox").value("");
        $("#filtro_Inspeccion").data("kendoComboBox").value("");
        $("#filtro_Tipo_Servicio").data("kendoComboBox").value("");

        cargarGridConsultaInspectorView();


    });

    $('#txtMatricula').keypress(function (e) {
        if (e.keyCode == 13 && $.trim($(this).val()).length > 0) {
            //bloquoteObject();
            //$("#gridConsultaInspector").data("kendoGrid").dataSource.read();
            cargarGridConsultaInspector();
            //$.unblockUI();
        }
    });



    $("#addCorreccionAeronave").click(function () {
        var grid = $("#gridConsultaInspector").data("kendoGrid");

        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var url = $(this).attr('data-url') + '?Index=' + itemData.XAERONAVEPA;
            window.location = url;
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#addAsigInspecciones").click(function () {
        var grid = $("#gridConsultaInspector").data("kendoGrid");

        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var url = $(this).attr('data-url') + '?XASIGNACION=' + itemData.XASIGINSPECCIONPA + '&XAERONAVEPA=' + itemData.XAERONAVEPA + '&XAERONAVEPABANDEJA=' + itemData.XAERONAVE_PA_BANDEJA;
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

});

function cargarGridConsultaInspectorView() {
    $("#gridConsultaInspector").html('');

    $("#gridConsultaInspector").kendoGrid({

        //autoBind: false,
        dataSource: "",
        scrollable: true,
        pageable: true,
        selectable: true,
        columns: [
            {
                field: "",
                width: 200,
                title: "REG. DE LA INSPECCIÓN",
                template: "# if (XINSPECCION == 0) {# <div style='background-color:dodgerblue'>&nbsp;</div> # } else {# <div style='background-color:lightseagreen'>&nbsp;</div> #} #"
            }, {
                field: "XASIGINSPECCIONPA",
                width: 90,
                title: "ID_ASIG_INSPECCION_PA",
                hidden: true
            }, {
                field: "XASIGINSPECTORPA",
                width: 90,
                title: "ID_ASIG_INSPECTOR_PA",
                hidden: true
            }, {
                field: "XAERONAVEPA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "CONTREGISTRO",
                hidden: true
            }, {
                field: "XRAZONSOCIAL",
                title: "RAZÓN SOCIAL",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRÍCULA",
                width: 170
            }, {
                field: "NUMERO_SERIE",
                title: "SERIE",
                width: 170
            }, {
                field: "XCATEGORIAAERONAVE",
                title: "CATEGORÍA AERONAVE",
                width: 180
            }, {
                field: "XDESRAP",
                title: "RAP",
                width: 190
            }, {
                field: "XDATOSINSPECCIONPA",
                width: 90,
                title: "ID_DATOS_INSPECCION_PA",
                hidden: true
            }, {
                field: "XESTADOAERONAVE",
                width: 90,
                title: "ESTADOAERONAVE",
                hidden: true
            }, {
                field: "XAERONAVE_PA_BANDEJA",
                width: 90,
                title: "ID_AERONAVE_PA_BANDEJA",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                width: 90,
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XINSPECCION",
                width: 90,
                title: "ID_INSPECCION",
                hidden: true
            }, {
                field: "XDESCRIPINSPECCION",
                width: 190,
                title: "INSPECCIÓN"
            }]
    });


}

function cargarGridConsultaInspector() {

    bloquoteObject();

    $("#gridConsultaInspector").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ConsultaBandejaInspectorPADM/ListarConsultaInspector",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {                
                return JSON.stringify({ objtxtRazonSocial: $('#txtRazonSocial').val(), objtxtMatricula: $('#txtMatricula').val(), objtxtSerie: $('#txtSerie').val(), objfiltro_Tipo_Aeronave: $('#filtro_Tipo_Aeronave').val(), objfiltro_Tipo_Servicio: $('#filtro_Tipo_Servicio').val(), objfiltro_Inspeccion: $('#filtro_Inspeccion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_CONSULBANDEJAINSPECTOR",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XASIGINSPECCIONPA: { type: "string" },
                    XASIGINSPECTORPA: { type: "string" },
                    XAERONAVEPA: { type: "string" },
                    XCONTREGISTRO: { type: "string" },
                    XRAZONSOCIAL: { type: "string" },
                    MATRICULA: { type: "string" },
                    NUMERO_SERIE: { type: "string" },
                    XCATEGORIAAERONAVE: { type: "string" },
                    XDESRAP: { type: "string" },
                    XDATOSINSPECCIONPA: { type: "string" },
                    XESTADOAERONAVE: { type: "string" },
                    XAERONAVE_PA_BANDEJA: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    XINSPECCION: { type: "string" },
                    XDESCRIPINSPECCION: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridConsultaInspector").kendoGrid({

        //autoBind: false,
        dataSource: dataSource,        
        scrollable: true,
        pageable: true,
        dataBound: function () {
            $.unblockUI();
            var count = grid.dataSource.total();
            if (count == 0 /*&& $("#txtRazonSocial").val() != ""*/) {
                bootbox.alert("No se encontraron datos");
            }
        },
        selectable: true,
        columns: [
            {
                field: "",
                width: 200,
                title: "REG. DE LA INSPECCIÓN",
                template: "# if (XINSPECCION == 0) {# <div style='background-color:dodgerblue'>&nbsp;</div> # } else {# <div style='background-color:lightseagreen'>&nbsp;</div> #} #"
            }, {
                field: "XASIGINSPECCIONPA",
                width: 90,
                title: "ID_ASIG_INSPECCION_PA",
                hidden: true
            }, {
                field: "XASIGINSPECTORPA",
                width: 90,
                title: "ID_ASIG_INSPECTOR_PA",
                hidden: true
            }, {
                field: "XAERONAVEPA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "CONTREGISTRO",
                hidden: true
            }, {
                field: "XRAZONSOCIAL",
                title: "RAZÓN SOCIAL",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRÍCULA",
                width: 170
            }, {
                field: "NUMERO_SERIE",
                title: "SERIE",
                width: 170
            }, {
                field: "XCATEGORIAAERONAVE",
                title: "CATEGORÍA AERONAVE",
                width: 180
            }, {
                field: "XDESRAP",
                title: "RAP",
                width: 190
            }, {
                field: "XDATOSINSPECCIONPA",
                width: 90,
                title: "ID_DATOS_INSPECCION_PA",
                hidden: true
            }, {
                field: "XESTADOAERONAVE",
                width: 90,
                title: "ESTADOAERONAVE",
                hidden: true
            }, {
                field: "XAERONAVE_PA_BANDEJA",
                width: 90,
                title: "ID_AERONAVE_PA_BANDEJA",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                width: 90,
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XINSPECCION",
                width: 90,
                title: "ID_INSPECCION",
                hidden: true
            }, {
                field: "XDESCRIPINSPECCION",
                width: 190,
                title: "INSPECCIÓN"
            }]
    }).data("kendoGrid");

}