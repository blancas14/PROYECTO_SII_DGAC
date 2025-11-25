$(document).ready(function () {
    $(window).load(function () {

        cargaTipoAeronave();
        cargaFabricante();

        cargarGridTipoAeronavePA('');


        $("#btnBuscarModeloTipoAeronavePA").click(function () {

            cargarGridTipoAeronavePA($("#filtro_Descripcion").val());

        });

        $("#btnLimpiarTipoModeloPA").click(function () {
            $("#filtro_Descripcion").val('');
            $("#filtro_Tipo_Aeronave").data("kendoComboBox").value('');
            $("#filtro_Fabricante").data("kendoComboBox").value('');
            cargarGridTipoAeronavePA('');
        });

    });


    $("#addModifyTipoModeloAeronavePA").click(function () {


        var dataDetalleModeloPA = $("#gridTipoAeronavePA").data("kendoGrid");
        var itemDataModeloPA = dataDetalleModeloPA.dataItem(dataDetalleModeloPA.select());
        if (itemDataModeloPA != undefined) {

            var url = $(this).attr('data-url') + '?IDMODELOTIPOAERONAVEPA=' + itemDataModeloPA.XMODELOTIPOAERONAVEPA;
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

    /*BUSQUEDA RAPIDA*/
    $('#filtro_Descripcion').typeahead({
        source: function (query, process) {

            var _t_aeronave = $('#filtro_Tipo_Aeronave').val();
            var _fabricante = $('#filtro_Fabricante').val();

            return $.ajax({
                datatype: 'json',
                url: '/ModeloTipoAeronavePA/ListarModeloTipoAeronavePAA',
                type: 'GET',
                contentType: "application/json",
                data: { Filtro: query, _t_aeronave: _t_aeronave, _fabricante: _fabricante },
                success: function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            var _string = item.label;
            cargarGridTipoAeronavePA(_string);
        }
    });

    $('#filtro_Descripcion').keypress(function (e) {
        if (e.keyCode == 13 && $.trim($(this).val().length == 0)) {
            cargarGridTipoAeronavePA('');
        }
    });



});

function cargarGridTipoAeronavePA(string) {
    $("#gridTipoAeronavePA").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ModeloTipoAeronavePA/ListarModeloTipoAeronavePA",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: string, objTipoAeronave: $('#filtro_Tipo_Aeronave').val(), objFabricante: $('#filtro_Fabricante').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_MODELO_TIPO_AERONAVE_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XMODELOTIPOAERONAVEPA: { type: "string" },
                    XFABRICANTEPA: { type: "string" },
                    DESFABRICANTEPA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    XTIPOAERONAVEPA: { type: "string" },
                    DESTIPOAERONAVEPA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 15,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoAeronavePA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //height: 400,
        columns: [
            {
                field: "XMODELOTIPOAERONAVEPA",
                title: "XMODELOTIPOAERONAVEPA",
                hidden: true
            }, {
                field: "XFABRICANTEPA",
                title: "XFABRICANTEPA",
                hidden: true
            }, {
                field: "DESFABRICANTEPA",
                title: "<div style='text-align:center;'><strong>FABRICANTE</strong></div>",
                flex: 1
            }, {
                field: "DESCRIPCION",
                title: "<div style='text-align:center;'><strong>DESCRIPCION</strong></div>",
                flex: 1
            }, {
                field: "XTIPOAERONAVEPA",
                title: "XTIPOAERONAVEPA",
                hidden: true
            }, {
                field: "DESTIPOAERONAVEPA",
                title: "<div style='text-align:center;'><strong>TIPO DE AERONAVE</strong></div>",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO ?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");
}


function cargaTipoAeronave() {

    $.ajax({
        datatype: 'json',
        url: '/ModeloTipoAeronavePA/cargaTipoAeronave',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');

            $("#filtro_Tipo_Aeronave").html('');

            $("#filtro_Tipo_Aeronave").kendoComboBox({
                placeholder: "Seleccione Tipo Aeronave",
                dataTextField: "DESCRIPCION",
                dataValueField: "XTIPOAERONAVEPA",
                filter: "contains",
                dataSource: JsonResponse.l_TipoAeronave,
                change: function () {
                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            //console.log(JsonResponse.l_TipoModelo);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}

function cargaFabricante() {

    $.ajax({
        datatype: 'json',
        url: '/ModeloPA/cargaFabricante',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');

            $("#filtro_Fabricante").html('');

            $("#filtro_Fabricante").kendoComboBox({
                placeholder: "Seleccione Fabricante",
                dataTextField: "DESCRIPCION",
                dataValueField: "XFABRICANTEPA",
                filter: "contains",
                dataSource: JsonResponse.l_Fabricante,
                change: function () {
                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            //console.log(JsonResponse.l_Fabricante);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}
