$(document).ready(function () {

    TablaNueva();


    $("#filtro_Tipo_Aeronave").kendoComboBox({
        placeholder: "TIPO AERONAVE",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#filtro_Tipo_Asignacion").kendoComboBox({
        placeholder: "ASIGNACION",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#filtro_Tipo_Servicio").kendoDropDownList({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        optionLabel: {
            text: "[SELECCIONE]",
            value: ""
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#txtRazonSocial").kendoDropDownList({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        optionLabel: {
            text: "[SELECCIONE]",
            value: ""
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });
    $("#txtRazonSocial").data("kendoDropDownList").value("");
    $("#filtro_Tipo_Servicio").data("kendoDropDownList").value("");

    

    $("#btnBuscarAsignacionInspector").click(function () {


        checkedIds = {};

        $(".k-state-selected input[type=checkbox]").each(function () {
            if (typeof this.checked != "undefined") {
                if (this.checked) {
                    this.checked = false;
                }
            }
        });
        $(".k-state-selected").removeClass("k-state-selected");

        cargarGridAsignaInspectorPA();
    });

    $('#txtMatricula').keypress(function (e) {
        if (e.keyCode == 13) {
            checkedIds = {};

            $(".k-state-selected input[type=checkbox]").each(function () {
                if (typeof this.checked != "undefined") {
                    if (this.checked) {
                        this.checked = false;
                    }
                }
            });
            $(".k-state-selected").removeClass("k-state-selected");

            cargarGridAsignaInspectorPA();
        }
    });

    $("#btnLimpiarAsigInsp").click(function () {
        //$("#txtRazonSocial").val('');
        $("#txtRazonSocial").data("kendoDropDownList").value('');
        $("#txtMatricula").val('');
        $("#txtSerie").val('');
        $("#filtro_Tipo_Aeronave").val('');
        //$("#filtro_Tipo_Servicio").val('');
        $("#filtro_Tipo_Asignacion").val('');
        $("#filtro_Tipo_Servicio").data("kendoDropDownList").value('');



        checkedIds = {};

        $(".k-state-selected input[type=checkbox]").each(function () {
            if (typeof this.checked != "undefined") {
                if (this.checked) {
                    this.checked = false;
                }
            }
        });
        $(".k-state-selected").removeClass("k-state-selected");

        cargarGridAsignaInspectorPA();
    });




    $("#addAsigInspector").click(function () {
        var grid = $("#gridAsignaInspectorPA").data("kendoGrid");
        var selectedRowsIns = $(".k-state-selected", "#gridAsignaInspectorPA");

        var selectedItem = grid.dataItem(selectedRowsIns[0]);

        //var TIPOASIGNACION = selectedItem.XTIPOASIGNACION;
        var ASIGNADO = 2;
        var flag = 0;
        //console.log(TIPOASIGNACION);

        $.each(checkedIds, function (index, item) {

            if (ASIGNADO == item.ESTADOASIGNACION) {
                flag = 1;
            }
            //console.log(ASIGNADO);
            //console.log(item.ESTADOASIGNACION);
            //console.log(ASIGNADO);
        });
        //console.log(flag);




        if (selectedItem != undefined) {

            if (flag == 0) {
                //alert('11');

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
            }
            else {
                bootbox.alert("Seleccione solo lo registros que faltan asignar inspector");
            }


        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });


    $("#btnReasignarInspeccion").bind("click", function () {

        var grid = $("#gridAsignaInspectorPA").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#gridAsignaInspectorPA");
        var selectedItem = grid.dataItem(selectedRows[0]);

        var NOASIGNADO = 1;
        var INSPECCION = 1;
        var flag = 0;
        //console.log(TIPOASIGNACION);


        $.each(checkedIds, function (index, item) {

            if (NOASIGNADO == item.ESTADOASIGNACION) {
                flag = 1;

            }
            else if (INSPECCION == item.ID_INSPECCION) {
                flag = 1;
            }

            console.log(NOASIGNADO);
            console.log(item.ESTADOASIGNACION);
            console.log(INSPECCION);
            console.log(item.ID_INSPECCION);
        });
        console.log(flag);


        if (selectedItem != undefined) {
            if (flag == 0) {
                bootbox.confirm("¿Desea reasignar los inspectores de los registros seleccionados ?", function (res) {
                    if (res) {

                        var ListReasignarInspectores = [];
                        $.each(checkedIds, function (index, item) {

                            var T_GENM_ASIG_INSPECCION_PA = {
                                ID_ASIG_INSPECCION_PA: 0,
                                ID_AERONAVE_PA: 0,
                                FECHA_ASIGNACION: null,
                                OBSERVACION: 0,
                                FLG_ESTADO: null,
                                ID_USUARIO_REG: null,
                                FEC_REG: null,
                                ID_USUARIO_ACT: null,
                                FEC_ACT: null,
                                XIDASIGINSPECCIONPA: 0,
                                XIDAERONAVEPA: item.IDAERONAVEPA
                            }

                            ListReasignarInspectores.push(T_GENM_ASIG_INSPECCION_PA);
                        });
                        console.log(ListReasignarInspectores);

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/AsignaInspectorPA/ReasignarInspeccion',
                            type: 'POST',
                            data: JSON.stringify({ objReasignarInspeccion: ListReasignarInspectores }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divError", "ulListaError", data.errores);
                                } else {
                                    cargarGridAsignaInspectorPA();
                                    //window.location = data.url;
                                }
                                desbloqObject();

                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            console.log("Request Failed: " + err);
                            desbloqObject();
                        });

                    }
                });
            }
            else {
                bootbox.alert("Seleccione solo lo registros que tengan el estado de inspeccion pendiente para reasignar la inspección");
            }
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });

    $("#btnReasignarInspecciones").click(function () {
        console.log('1');
        var grid = $("#gridAsignaInspectorPA").data("kendoGrid");
        var selectedRowsIns = $(".k-state-selected", "#gridAsignaInspectorPA");

        var selectedItem = grid.dataItem(selectedRowsIns[0]);

        
        var TIPOASIGNACION = 1;        
        var flag = 0;

        //console.log(TIPOASIGNACION);

        $.each(checkedIds, function (index, item) {

            if (TIPOASIGNACION == item.ESTADOASIGNACION) {
                flag = 1;

            }

            console.log(TIPOASIGNACION);
            console.log(item.ESTADOASIGNACION);
            
        });
        console.log(flag);


        if (selectedItem != undefined) {

            if (flag == 0) {
                //alert('11');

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
            }
            else {
                bootbox.alert("Seleccione solo lo registros que han tenido al menos una asignación para realizar la reasignación de inspectores");
            }


        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });


    //cargarGridAsignaInspectorPA();

});

var checkedIds = {};

//on click of the checkbox:
function selectRow() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridAsignaInspectorPA").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        
        //-select the row
        row.addClass("k-state-selected");
        checkedIds[dataItem.id] = { "IDAERONAVEPA": dataItem.XAERONAVE_PA, "ESTADOASIGNACION": dataItem.XTIPOASIGNACION, "ID_INSPECCION": dataItem.XINSPECCION, "CONTREGISTRO": dataItem.XCONTREGISTRO };

    } else {
        //-remove selection
        
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
    }
    
}

function cargarGridAsignaInspectorPA() {
    bloquoteObject();
    //$.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    $("#gridAsignaInspectorPA").html('');
    

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AsignaInspectorPA/ListarAsigInspector",
                contentType: "application/json",
                dataType: 'json',


            },
            parameterMap: function (options, operation) {
                //string txtMatricula, string txtSerie, string XESTADO, int page = 0, int pageSize = 10
                return JSON.stringify({ objtxtRazonSocial: $('#txtRazonSocial').val(), objtxtMatricula: $('#txtMatricula').val(), objtxtSerie: $('#txtSerie').val(), objfiltro_Tipo_Aeronave: $('#filtro_Tipo_Aeronave').val(), objfiltro_Tipo_Servicio: $('#filtro_Tipo_Servicio').val(), objfiltro_Tipo_Asignacion: $('#filtro_Tipo_Asignacion').val(), page: options.page, pageSize: options.pageSize });

            }
        },
        schema: {
            data: "l_GENM_ASIGINSPECTPA",
            total: "pageSize",
            type: 'json',
            model: {
                id: "XAERONAVE_PA_BANDEJA",
                fields: {
                    XAERONAVE_PA_BANDEJA: { editable: false, nullable: true },
                    XBANDEJA: { type: "string" },
                    XAERONAVE_PA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    XRAZONSOCIAL: { type: "string" },
                    MATRICULA: { type: "string" },
                    NUMERO_SERIE: { type: "string" },
                    XCATEGORIAAERONAVE: { type: "string" },
                    XTIPOASIGNACION: { type: "string" },
                    XINSPECCION: { type: "string" },
                    XDESCRIPINSPECCION: { type: "string" },
                    XCONTREGISTRO: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridAsignaInspectorPA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        dataBound: function () {
            $.unblockUI();

            var count = grid.dataSource.total();
            if (count == 0 ) {
                bootbox.alert("No se encontraron datos");
            }
        },
        //selectable: "multiple",
        columns: [
            {
                title: "MARCAR",
                width: 80,
                template: "<input type='checkbox' class='checkbox' />"
            }, {
                field: "",
                width: 180,
                title: "ESTADO ASIGNACIÓN",
                template: "# if (XTIPOASIGNACION == 2) {# <div style='background-color:LightSeaGreen'>&nbsp;</div> # } else {# <div style='background-color:DodgerBlue'>&nbsp;</div> #} #"
            },
            {
                field: "XAERONAVE_PA_BANDEJA",
                width: 90,
                title: "ID_AEROPABAN",
                hidden: true
            }, {
                field: "XBANDEJA",
                width: 90,
                title: "ID_BANDEJA",
                hidden: true
            }, {
                field: "XAERONAVE_PA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCION",
                flex: 1,
                hidden: true
            }, {
                field: "XRAZONSOCIAL",
                title: "RAZÓN SOCIAL",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRÍCULA",
                flex: 1
            }, {
                field: "NUMERO_SERIE",
                title: "SERIE",
                flex: 1
            }, {
                field: "XCATEGORIAAERONAVE",
                title: "CATEGORÍA AERONAVE",
                flex: 1
            }, {
                field: "XTIPOASIGNACION",
                width: 90,
                title: "TIPO_ASIGNACION",
                hidden: true
            }, {
                field: "XINSPECCION",
                width: 90,
                title: "ID_INSPECCION",
                hidden: true
            }, {
                field: "XDESCRIPINSPECCION",
                width: 120,
                title: "INSPECCIÓN"
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "CONTREGISTRO",
                hidden: true
            }]
    }).data("kendoGrid");

    //bind click event to the checkbox
    grid.table.on("click", ".checkbox", selectRow);
}

function TablaNueva() {
    var grid = $("#gridAsignaInspectorPA").kendoGrid({

        //dataSource: dataSource,
        //scrollable: true,
        pageable: true,
        beforeSend: function () {
            bloquoteObject();
            console.log('Entro');
        },
        dataBound: function () {
            $.unblockUI();
            //console.log('salio');
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        //selectable: "multiple",
        columns: [
            {
                title: "MARCAR",
                width: 80,
                template: "<input type='checkbox' class='checkbox' />"
            }, {
                field: "",
                width: 180,
                title: "ESTADO ASIGNACIÓN",
                template: "# if (XTIPOASIGNACION == 2) {# <div style='background-color:LightSeaGreen'>&nbsp;</div> # } else {# <div style='background-color:DodgerBlue'>&nbsp;</div> #} #"
            },
            {
                field: "XAERONAVE_PA_BANDEJA",
                width: 90,
                title: "ID_AEROPABAN",
                hidden: true
            }, {
                field: "XBANDEJA",
                width: 90,
                title: "ID_BANDEJA",
                hidden: true
            }, {
                field: "XAERONAVE_PA",
                width: 90,
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCION",
                flex: 1,
                hidden: true
            }, {
                field: "XRAZONSOCIAL",
                title: "RAZÓN SOCIAL",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRÍCULA",
                flex: 1
            }, {
                field: "NUMERO_SERIE",
                title: "SERIE",
                flex: 1
            }, {
                field: "XCATEGORIAAERONAVE",
                title: "CATEGORÍA AERONAVE",
                flex: 1
            }, {
                field: "XTIPOASIGNACION",
                width: 90,
                title: "TIPO_ASIGNACION",
                hidden: true
            }, {
                field: "XINSPECCION",
                width: 90,
                title: "ID_INSPECCION",
                hidden: true
            }, {
                field: "XDESCRIPINSPECCION",
                width: 120,
                title: "INSPECCIÓN"
            }, {
                field: "XCONTREGISTRO",
                width: 90,
                title: "CONTREGISTRO",
                hidden: true
            }]
    }).data("kendoGrid");
}